#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Verpha.PicEaseMini
{
    internal class PicEaseMini_Image : IDisposable
    {
        #region Properties
        #region Core
        private readonly PicEaseMini_Enums.BehaviourMode behaviourMode;
        private readonly Texture2D originalImage;
        private readonly ComputeShader computeShader;
        private readonly EditorWindow editorWindow;
        private readonly TextureImporterSettings originalImageImporterSettings;
        private readonly int originalMaxTextureSize;
        private readonly TextureImporterCompression originalTextureCompression;

        private RenderTexture resultTexture;
        private Texture2D readbackTexture;

        private readonly int mainKernelHandle;
        private readonly int threadGroupsX;
        private readonly int threadGroupsY;

        private bool isReadbackInProgress = false;
        #endregion

        #region Adjustments
        public float VibranceMagnitude { get; set; } = 0f;
        public float SaturationMagnitude { get; set; } = 0f;
        public float TemperatureMagnitude { get; set; } = 0f;
        public float TintMagnitude { get; set; } = 0f;
        public float HueMagnitude { get; set; } = 0f;
        public float GammaMagnitude { get; set; } = 0f;
        public float BrightnessMagnitude { get; set; } = 0f;
        public float ExposureMagnitude { get; set; } = 0f;
        public float ContrastMagnitude { get; set; } = 0f;
        public float BlackMagnitude { get; set; } = 0f;
        public float WhiteMagnitude { get; set; } = 0f;
        public float ShadowMagnitude { get; set; } = 0f;
        public float HighlightMagnitude { get; set; } = 0f;
        public float BloomMagnitude { get; set; } = 0f;
        public float SharpenMagnitude { get; set; } = 0f;
        public float ClarityMagnitude { get; set; } = 0f;
        public float SmoothMagnitude { get; set; } = 0f;
        public float BlurMagnitude { get; set; } = 0f;
        public float GlamourMagnitude { get; set; } = 0f;
        public float DehazeMagnitude { get; set; } = 0f;
        public float GrainMagnitude { get; set; } = 0f;
        public float VignetteMagnitude { get; set; } = 0f;
        public float ChromaticAberrationMagnitude { get; set; } = 0f;
        public float PixelateMagnitude { get; set; } = 0f;
        public float PosterizeMagnitude { get; set; } = 0f;
        public float SobelEdgeMagnitude { get; set; } = 0f;

        private float prevVibranceMagnitude;
        private float prevSaturationMagnitude;
        private float prevTemperatureMagnitude;
        private float prevTintMagnitude;
        private float prevHueMagnitude;
        private float prevGammaMagnitude;
        private float prevBrightnessMagnitude;
        private float prevExposureMagnitude;
        private float prevContrastMagnitude;
        private float prevBlackMagnitude;
        private float prevWhiteMagnitude;
        private float prevShadowMagnitude;
        private float prevHighlightMagnitude;
        private float prevBloomMagnitude;
        private float prevSharpenMagnitude;
        private float prevClarityMagnitude;
        private float prevSmoothMagnitude;
        private float prevBlurMagnitude;
        private float prevGlamourMagnitude;
        private float prevDehazeMagnitude;
        private float prevGrainMagnitude;
        private float prevVignetteMagnitude;
        private float prevChromaticAberrationMagnitude;
        private float prevPixelateMagnitude;
        private float prevPosterizeMagnitude;
        private float prevSobelEdgeMagnitude;
        #endregion

        #region Colorize
        private const int maxColorReplacements = 20;

        private readonly List<Color> sourceColors = new();
        private readonly List<Color> targetColors = new();

        private bool hasTemporaryColorReplacement = false;
        private Color temporarySourceColor;
        private Color temporaryTargetColor;

        public float ColorizeThreshold { get; set; } = 0.1f;
        public float ColorizeSmoothness { get; set; } = 0.1f;

        private int prevEffectiveColorReplacementCount;
        private float prevColorizeThreshold;
        private float prevColorizeSmoothness;
        #endregion
        #endregion

        #region Constructor
        public PicEaseMini_Image(Texture2D originalImage, ComputeShader shader, EditorWindow window, TextureImporterSettings originalImporterSettings, int originalMaxTextureSize, TextureImporterCompression originalTextureCompression)
        {
            this.behaviourMode = PicEaseMini_Settings.ImageEditorBehaviourMode;
            this.originalImage = originalImage != null ? originalImage : throw new ArgumentNullException(nameof(originalImage));
            this.computeShader = shader != null ? shader : throw new ArgumentNullException(nameof(shader));
            this.editorWindow = window;
            this.originalImageImporterSettings = originalImporterSettings;
            this.originalMaxTextureSize = originalMaxTextureSize;
            this.originalTextureCompression = originalTextureCompression;

            resultTexture = new(originalImage.width, originalImage.height, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear)
            {
                enableRandomWrite = true
            };
            resultTexture.Create();
            resultTexture.filterMode = originalImage.filterMode;

            Graphics.Blit(originalImage, resultTexture);

            if (behaviourMode == PicEaseMini_Enums.BehaviourMode.Synced)
            {
                readbackTexture = new(resultTexture.width, resultTexture.height, TextureFormat.RGBAFloat, false)
                {
                    filterMode = originalImage.filterMode
                };
            }

            mainKernelHandle = computeShader.FindKernel("CSMain");
            computeShader.SetTexture(mainKernelHandle, "InputTexture", originalImage);
            computeShader.SetTexture(mainKernelHandle, "Result", resultTexture);

            PicEaseMini_Enums.ThreadGroupSize threadGroupSize = PicEaseMini_Settings.ImageEditorThreadGroupSize;
            float divisionFactor = threadGroupSize switch
            {
                PicEaseMini_Enums.ThreadGroupSize.EightByEight => 8.0f,
                PicEaseMini_Enums.ThreadGroupSize.SixteenBySixteen => 16.0f,
                PicEaseMini_Enums.ThreadGroupSize.ThirtyTwoByThirtyTwo => 32.0f,
                _ => 16.0f,
            };
            threadGroupsX = Mathf.CeilToInt(originalImage.width / divisionFactor);
            threadGroupsY = Mathf.CeilToInt(originalImage.height / divisionFactor);

            ResetComputeShaderParameters();
            CacheAdjustmentsParameters();
            CacheColorizeParameters();
        }
        #endregion

        #region Accessors
        public Texture GetResultTexture()
        {
            if (behaviourMode == PicEaseMini_Enums.BehaviourMode.Synced)
            {
                return readbackTexture != null ? readbackTexture : originalImage;
            }
            return resultTexture;
        }

        public Texture2D GetFinalTexture2D()
        {
            ApplyAdjustments();
            ApplyColorize();

            RenderTexture tempRT = RenderTexture.GetTemporary(resultTexture.width, resultTexture.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            Graphics.Blit(resultTexture, tempRT);

            Texture2D exportTexture = new(resultTexture.width, resultTexture.height, originalImage.format, false)
            {
                alphaIsTransparency = originalImage.alphaIsTransparency,
                wrapMode = originalImage.wrapMode,
                filterMode = originalImage.filterMode,
            };

            RenderTexture currentRT = RenderTexture.active;
            RenderTexture.active = tempRT;
            exportTexture.ReadPixels(new(0, 0, tempRT.width, tempRT.height), 0, 0);
            exportTexture.Apply();
            RenderTexture.active = currentRT;
            RenderTexture.ReleaseTemporary(tempRT);

            return exportTexture;
        }

        public void SetTextureImporterSettings(string relativePath)
        {
            TextureImporter importer = AssetImporter.GetAtPath(relativePath) as TextureImporter;
            if (importer != null)
            {
                if (originalImageImporterSettings != null)
                {
                    importer.SetTextureSettings(originalImageImporterSettings);
                    importer.maxTextureSize = originalMaxTextureSize;
                    importer.textureCompression = originalTextureCompression;
                    importer.SaveAndReimport();
                }
            }
        }
        #endregion

        #region Methods
        public void ApplyAdjustments()
        {
            if (behaviourMode == PicEaseMini_Enums.BehaviourMode.Synced)
            {
                if (isReadbackInProgress) return;
                isReadbackInProgress = true;
            }

            SetShaderFloatIfChanged("VibranceMagnitude", VibranceMagnitude, ref prevVibranceMagnitude);
            SetShaderFloatIfChanged("SaturationMagnitude", SaturationMagnitude, ref prevSaturationMagnitude);
            SetShaderFloatIfChanged("TemperatureMagnitude", TemperatureMagnitude, ref prevTemperatureMagnitude);
            SetShaderFloatIfChanged("TintMagnitude", TintMagnitude, ref prevTintMagnitude);
            SetShaderFloatIfChanged("HueMagnitude", HueMagnitude, ref prevHueMagnitude);
            SetShaderFloatIfChanged("GammaMagnitude", GammaMagnitude, ref prevGammaMagnitude);
            SetShaderFloatIfChanged("BrightnessMagnitude", BrightnessMagnitude, ref prevBrightnessMagnitude);
            SetShaderFloatIfChanged("ExposureMagnitude", ExposureMagnitude, ref prevExposureMagnitude);
            SetShaderFloatIfChanged("ContrastMagnitude", ContrastMagnitude, ref prevContrastMagnitude);
            SetShaderFloatIfChanged("BlackMagnitude", BlackMagnitude, ref prevBlackMagnitude);
            SetShaderFloatIfChanged("WhiteMagnitude", WhiteMagnitude, ref prevWhiteMagnitude);
            SetShaderFloatIfChanged("ShadowMagnitude", ShadowMagnitude, ref prevShadowMagnitude);
            SetShaderFloatIfChanged("HighlightMagnitude", HighlightMagnitude, ref prevHighlightMagnitude);
            SetShaderFloatIfChanged("SharpenMagnitude", SharpenMagnitude, ref prevSharpenMagnitude);
            SetShaderFloatIfChanged("ClarityMagnitude", ClarityMagnitude, ref prevClarityMagnitude);
            SetShaderFloatIfChanged("BloomMagnitude", BloomMagnitude, ref prevBloomMagnitude);
            SetShaderFloatIfChanged("SmoothMagnitude", SmoothMagnitude, ref prevSmoothMagnitude);
            SetShaderFloatIfChanged("BlurMagnitude", BlurMagnitude, ref prevBlurMagnitude);
            SetShaderFloatIfChanged("GlamourMagnitude", GlamourMagnitude, ref prevGlamourMagnitude);
            SetShaderFloatIfChanged("DehazeMagnitude", DehazeMagnitude, ref prevDehazeMagnitude);
            SetShaderFloatIfChanged("GrainMagnitude", GrainMagnitude, ref prevGrainMagnitude);
            SetShaderFloatIfChanged("VignetteMagnitude", VignetteMagnitude, ref prevVignetteMagnitude);
            SetShaderFloatIfChanged("ChromaticAberrationMagnitude", ChromaticAberrationMagnitude, ref prevChromaticAberrationMagnitude);
            SetShaderFloatIfChanged("PixelateMagnitude", PixelateMagnitude, ref prevPixelateMagnitude);
            SetShaderFloatIfChanged("PosterizeMagnitude", PosterizeMagnitude, ref prevPosterizeMagnitude);
            SetShaderFloatIfChanged("SobelEdgeMagnitude", SobelEdgeMagnitude, ref prevSobelEdgeMagnitude);

            computeShader.Dispatch(mainKernelHandle, threadGroupsX, threadGroupsY, 1);

            if (behaviourMode == PicEaseMini_Enums.BehaviourMode.Synced)
            {
                AsyncGPUReadback.Request(resultTexture, 0, TextureFormat.RGBAFloat, OnCompleteReadback);
            }
            else
            {
                editorWindow.Repaint();
            }
        }

        #region Colorize
        public void ApplyColorize()
        {
            if (behaviourMode == PicEaseMini_Enums.BehaviourMode.Synced)
            {
                if (isReadbackInProgress) return;
                isReadbackInProgress = true;
            }

            int effectiveColorReplacementCount = sourceColors.Count + (hasTemporaryColorReplacement ? 1 : 0);

            SetShaderIntIfChanged("ColorReplacementCount", effectiveColorReplacementCount, ref prevEffectiveColorReplacementCount);
            SetShaderFloatIfChanged("ColorizeThreshold", ColorizeThreshold, ref prevColorizeThreshold);
            SetShaderFloatIfChanged("ColorizeSmoothness", ColorizeSmoothness, ref prevColorizeSmoothness);

            Vector4[] sourceColorArray = new Vector4[maxColorReplacements];
            Vector4[] targetColorArray = new Vector4[maxColorReplacements];

            for (int i = 0; i < sourceColors.Count; i++)
            {
                sourceColorArray[i] = sourceColors[i];
                targetColorArray[i] = targetColors[i];
            }

            if (hasTemporaryColorReplacement && sourceColors.Count < maxColorReplacements)
            {
                sourceColorArray[sourceColors.Count] = temporarySourceColor;
                targetColorArray[sourceColors.Count] = temporaryTargetColor;
            }

            computeShader.SetVectorArray("SourceColors", sourceColorArray);
            computeShader.SetVectorArray("TargetColors", targetColorArray);

            computeShader.Dispatch(mainKernelHandle, threadGroupsX, threadGroupsY, 1);

            if (behaviourMode == PicEaseMini_Enums.BehaviourMode.Synced)
            {
                AsyncGPUReadback.Request(resultTexture, 0, TextureFormat.RGBAFloat, OnCompleteReadback);
            }
            else
            {
                editorWindow.Repaint();
            }
        }

        public void AddColorReplacement(Color source, Color target)
        {
            if (sourceColors.Count < maxColorReplacements)
            {
                sourceColors.Add(source);
                targetColors.Add(target);
            }
            else
            {
                Debug.LogWarning("Maximum (Total: " + maxColorReplacements + ") number of color replacements reached.");
            }
        }

        public void RemoveColorReplacementAt(int index)
        {
            if (index >= 0 && index < sourceColors.Count)
            {
                sourceColors.RemoveAt(index);
                targetColors.RemoveAt(index);
            }
        }

        public void SetTemporaryColorReplacement(Color source, Color target)
        {
            hasTemporaryColorReplacement = true;
            temporarySourceColor = source;
            temporaryTargetColor = target;
        }

        public void ClearTemporaryColorReplacement()
        {
            hasTemporaryColorReplacement = false;
        }

        public void UpdateColorReplacementAt(int index, Color source, Color target)
        {
            if (index >= 0 && index < sourceColors.Count)
            {
                sourceColors[index] = source;
                targetColors[index] = target;
            }
        }

        public int GetColorReplacementCount() => sourceColors.Count;

        public Color GetSourceColor(int index) => sourceColors[index];

        public Color GetTargetColor(int index) => targetColors[index];

        private void ResetColorizeValues()
        {
            sourceColors.Clear();
            targetColors.Clear();
            ClearTemporaryColorReplacement();

            ColorizeThreshold = 0.1f;
            ColorizeSmoothness = 0.1f;
        }

        private void CacheColorizeParameters()
        {
            prevEffectiveColorReplacementCount = sourceColors.Count + (hasTemporaryColorReplacement ? 1 : 0);
            prevColorizeThreshold = ColorizeThreshold;
            prevColorizeSmoothness = ColorizeSmoothness;
        }
        #endregion

        private void SetShaderFloatIfChanged(string propertyName, float currentValue, ref float previousValue)
        {
            if (currentValue != previousValue)
            {
                computeShader.SetFloat(propertyName, currentValue);
                previousValue = currentValue;
            }
        }

        private void SetShaderIntIfChanged(string propertyName, int currentValue, ref int previousValue)
        {
            if (currentValue != previousValue)
            {
                computeShader.SetInt(propertyName, currentValue);
                previousValue = currentValue;
            }
        }

        private void OnCompleteReadback(AsyncGPUReadbackRequest request)
        {
            isReadbackInProgress = false;

            if (request.hasError)
            {
                Debug.LogError("GPU readback error detected.");
                return;
            }

            readbackTexture.LoadRawTextureData(request.GetData<byte>());
            readbackTexture.Apply();

            EditorApplication.delayCall += () =>
            {
                editorWindow.Repaint();
            };
        }

        public void ResetImageEffects()
        {
            ResetMagnitudeValues();
            ResetComputeShaderParameters();
            ApplyAdjustments();
            ResetColorizeValues();
            ApplyColorize();
            Graphics.Blit(originalImage, resultTexture);
        }

        private void ResetMagnitudeValues()
        {
            VibranceMagnitude = 0f;
            SaturationMagnitude = 0f;
            TemperatureMagnitude = 0f;
            TintMagnitude = 0f;
            HueMagnitude = 0f;
            GammaMagnitude = 0f;
            BrightnessMagnitude = 0f;
            ExposureMagnitude = 0f;
            ContrastMagnitude = 0f;
            BlackMagnitude = 0f;
            WhiteMagnitude = 0f;
            ShadowMagnitude = 0f;
            HighlightMagnitude = 0f;
            SharpenMagnitude = 0f;
            ClarityMagnitude = 0f;
            BloomMagnitude = 0f;
            SmoothMagnitude = 0f;
            BlurMagnitude = 0f;
            GlamourMagnitude = 0f;
            DehazeMagnitude = 0f;
            GrainMagnitude = 0f;
            VignetteMagnitude = 0f;
            ChromaticAberrationMagnitude = 0f;
            PixelateMagnitude = 0f;
            PosterizeMagnitude = 0f;
            SobelEdgeMagnitude = 0f;
        }

        private void ResetComputeShaderParameters()
        {
            computeShader.SetFloat("VibranceMagnitude", VibranceMagnitude);
            computeShader.SetFloat("SaturationMagnitude", SaturationMagnitude);
            computeShader.SetFloat("TemperatureMagnitude", TemperatureMagnitude);
            computeShader.SetFloat("TintMagnitude", TintMagnitude);
            computeShader.SetFloat("HueMagnitude", HueMagnitude);
            computeShader.SetFloat("GammaMagnitude", GammaMagnitude);
            computeShader.SetFloat("BrightnessMagnitude", BrightnessMagnitude);
            computeShader.SetFloat("ExposureMagnitude", ExposureMagnitude);
            computeShader.SetFloat("ContrastMagnitude", ContrastMagnitude);
            computeShader.SetFloat("BlackMagnitude", BlackMagnitude);
            computeShader.SetFloat("WhiteMagnitude", WhiteMagnitude);
            computeShader.SetFloat("ShadowMagnitude", ShadowMagnitude);
            computeShader.SetFloat("HighlightMagnitude", HighlightMagnitude);
            computeShader.SetFloat("SharpenMagnitude", SharpenMagnitude);
            computeShader.SetFloat("ClarityMagnitude", ClarityMagnitude);
            computeShader.SetFloat("BloomMagnitude", BloomMagnitude);
            computeShader.SetFloat("SmoothMagnitude", SmoothMagnitude);
            computeShader.SetFloat("BlurMagnitude", BlurMagnitude);
            computeShader.SetFloat("GlamourMagnitude", GlamourMagnitude);
            computeShader.SetFloat("DehazeMagnitude", DehazeMagnitude);
            computeShader.SetFloat("GrainMagnitude", GrainMagnitude);
            computeShader.SetFloat("VignetteMagnitude", VignetteMagnitude);
            computeShader.SetFloat("ChromaticAberrationMagnitude", ChromaticAberrationMagnitude);
            computeShader.SetFloat("PixelateMagnitude", PixelateMagnitude);
            computeShader.SetFloat("PosterizeMagnitude", PosterizeMagnitude);
            computeShader.SetFloat("SobelEdgeMagnitude", SobelEdgeMagnitude);

            // Colorize
            computeShader.SetInt("ColorReplacementCount", 0);
            computeShader.SetFloat("ColorizeThreshold", 0f);
            computeShader.SetFloat("ColorizeSmoothness", 0f);
            Vector4[] emptyColorArray = new Vector4[maxColorReplacements];
            computeShader.SetVectorArray("SourceColors", emptyColorArray);
            computeShader.SetVectorArray("TargetColors", emptyColorArray);
        }

        private void CacheAdjustmentsParameters()
        {
            prevVibranceMagnitude = VibranceMagnitude;
            prevSaturationMagnitude = SaturationMagnitude;
            prevTemperatureMagnitude = TemperatureMagnitude;
            prevTintMagnitude = TintMagnitude;
            prevHueMagnitude = HueMagnitude;
            prevGammaMagnitude = GammaMagnitude;
            prevBrightnessMagnitude = BrightnessMagnitude;
            prevExposureMagnitude = ExposureMagnitude;
            prevContrastMagnitude = ContrastMagnitude;
            prevBlackMagnitude = BlackMagnitude;
            prevWhiteMagnitude = WhiteMagnitude;
            prevShadowMagnitude = ShadowMagnitude;
            prevHighlightMagnitude = HighlightMagnitude;
            prevSharpenMagnitude = SharpenMagnitude;
            prevClarityMagnitude = ClarityMagnitude;
            prevBloomMagnitude = BloomMagnitude;
            prevSmoothMagnitude = SmoothMagnitude;
            prevBlurMagnitude = BlurMagnitude;
            prevGlamourMagnitude = GlamourMagnitude;
            prevDehazeMagnitude = DehazeMagnitude;
            prevGrainMagnitude = GrainMagnitude;
            prevVignetteMagnitude = VignetteMagnitude;
            prevChromaticAberrationMagnitude = ChromaticAberrationMagnitude;
            prevPixelateMagnitude = PixelateMagnitude;
            prevPosterizeMagnitude = PosterizeMagnitude;
            prevSobelEdgeMagnitude = SobelEdgeMagnitude;
        }
        #endregion

        #region IDisposable
        public void Dispose()
        {
            ResetMagnitudeValues();
            ResetComputeShaderParameters();
            ResetComputeShaderParameters();

            if (resultTexture != null)
            {
                if (RenderTexture.active == resultTexture) { RenderTexture.active = null; }
                resultTexture.Release();
                UnityEngine.Object.DestroyImmediate(resultTexture);
                resultTexture = null;
            }

            if (readbackTexture != null)
            {
                UnityEngine.Object.DestroyImmediate(readbackTexture);
                readbackTexture = null;
            }
        }
        #endregion
    }
}
#endif