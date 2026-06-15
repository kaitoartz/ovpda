#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace Verpha.PicEaseMini
{
    internal static class PicEaseMini_Operations
    {
        #region Methods
        #region Computer Shader Performance
        public static void EnsureComputeShaderProperties(string shaderFileName, PicEaseMini_Enums.PrecisionMode precisionModeSettings, PicEaseMini_Enums.ThreadGroupSize threadGroupSizeSettings)
        {
            string computeShaderPath = PicEaseMini_File.GetShaderFilePath(shaderFileName);
            if (string.IsNullOrEmpty(computeShaderPath))
            {
                Debug.LogError("Compute shader path is null or empty.");
                return;
            }

            string[] shaderLines = File.ReadAllLines(computeShaderPath);

            string currentPrecision = null;
            int currentThreadGroupSizeX = 0;
            int currentThreadGroupSizeY = 0;
            int currentThreadGroupSizeZ = 0;

            for (int i = 0; i < shaderLines.Length; i++)
            {
                string line = shaderLines[i];
                string trimmedLine = line.Trim();
                if (string.IsNullOrEmpty(trimmedLine) || trimmedLine.StartsWith("//") || trimmedLine.StartsWith("/*")) continue;

                if (currentPrecision == null)
                {
                    Match matchAnyPrecision = Regex.Match(trimmedLine, @"\b(half|float)([234])?\b");
                    if (matchAnyPrecision.Success)
                    {
                        currentPrecision = matchAnyPrecision.Groups[1].Value;
                        continue;
                    }
                }

                Match matchNumThreads = Regex.Match(trimmedLine, @"\[\s*numthreads\s*\(\s*(\d+)\s*,\s*(\d+)\s*,\s*(\d+)\s*\)\s*\]");
                if (matchNumThreads.Success)
                {
                    currentThreadGroupSizeX = int.Parse(matchNumThreads.Groups[1].Value);
                    currentThreadGroupSizeY = int.Parse(matchNumThreads.Groups[2].Value);
                    currentThreadGroupSizeZ = int.Parse(matchNumThreads.Groups[3].Value);
                    continue;
                }
            }

            string desiredPrecision = null;
            if (precisionModeSettings == PicEaseMini_Enums.PrecisionMode.Full)
            {
                desiredPrecision = "float";
            }
            else if (precisionModeSettings == PicEaseMini_Enums.PrecisionMode.Half)
            {
                desiredPrecision = "half";
            }

            int desiredThreadGroupSizeX, desiredThreadGroupSizeY, desiredThreadGroupSizeZ = 1;
            switch (threadGroupSizeSettings)
            {
                case PicEaseMini_Enums.ThreadGroupSize.EightByEight:
                    desiredThreadGroupSizeX = 8;
                    desiredThreadGroupSizeY = 8;
                    break;
                case PicEaseMini_Enums.ThreadGroupSize.SixteenBySixteen:
                    desiredThreadGroupSizeX = 16;
                    desiredThreadGroupSizeY = 16;
                    break;
                case PicEaseMini_Enums.ThreadGroupSize.ThirtyTwoByThirtyTwo:
                    desiredThreadGroupSizeX = 32;
                    desiredThreadGroupSizeY = 32;
                    break;
                default:
                    desiredThreadGroupSizeX = 16;
                    desiredThreadGroupSizeY = 16;
                    break;
            }

            bool needsUpdate = false;
            if (currentPrecision != desiredPrecision)
            {
                needsUpdate = true;
            }

            if (currentThreadGroupSizeX != desiredThreadGroupSizeX || currentThreadGroupSizeY != desiredThreadGroupSizeY || currentThreadGroupSizeZ != desiredThreadGroupSizeZ)
            {
                needsUpdate = true;
            }

            if (!needsUpdate)
            {
                return;
            }

            StringBuilder modifiedShader = new();
            for (int i = 0; i < shaderLines.Length; i++)
            {
                string line = shaderLines[i];
                string modifiedLine = line;

                if (currentPrecision != desiredPrecision)
                {
                    if (currentPrecision == "float" && desiredPrecision == "half")
                    {
                        modifiedLine = ReplacePrecision(modifiedLine, "float", "half");
                    }
                    else if (currentPrecision == "half" && desiredPrecision == "float")
                    {
                        modifiedLine = ReplacePrecision(modifiedLine, "half", "float");
                    }
                }

                Match matchNumThreads = Regex.Match(line, @"\[\s*numthreads\s*\(\s*(\d+)\s*,\s*(\d+)\s*,\s*(\d+)\s*\)\s*\]");
                if (matchNumThreads.Success)
                {
                    modifiedLine = $"[numthreads({desiredThreadGroupSizeX}, {desiredThreadGroupSizeY}, {desiredThreadGroupSizeZ})]";
                }

                modifiedShader.AppendLine(modifiedLine);
            }

            File.WriteAllText(computeShaderPath, modifiedShader.ToString(), Encoding.UTF8);
            AssetDatabase.Refresh();
            UpdateComputeShaderInstanceSessionCache(computeShaderPath);
        }

        private static string ReplacePrecision(string line, string fromPrecision, string toPrecision)
        {
            string[] patterns = { $"{fromPrecision}4", $"{fromPrecision}3", $"{fromPrecision}2", fromPrecision };
            foreach (string pattern in patterns)
            {
                string replacement = pattern.Replace(fromPrecision, toPrecision);
                line = Regex.Replace(line, $@"\b{pattern}\b", replacement);
            }
            return line;
        }

        private static void UpdateComputeShaderInstanceSessionCache(string shaderPath)
        {
            ComputeShader updatedComputeShader = AssetDatabase.LoadAssetAtPath<ComputeShader>(shaderPath);
            if (updatedComputeShader != null)
            {
                if (shaderPath == PicEaseMini_Constants.ImageComputeShader)
                {
                    PicEaseMini_Session.instance.ComputeShaderImage = updatedComputeShader;
                    PicEaseMini_Session.instance.IsComputeShaderImageProcessingLoaded = true;
                }
            }
            else
            {
                Debug.LogError("Failed to reload the compute shader after modification.");
            }
        }
        #endregion
        #endregion
    }
}
#endif