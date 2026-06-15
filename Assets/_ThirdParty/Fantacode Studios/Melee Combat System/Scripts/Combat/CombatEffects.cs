using FS_ThirdPerson;
using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
namespace FS_CombatSystem
{
    public class CombatEffects : MonoBehaviour
    {
        MeleeFighter meleeFighter;
        PlayerController player;

        [Header("Audio Settings")]
        [SerializeField] private AudioSource combatAudioSource;

        private void Awake()
        {
            meleeFighter = GetComponent<MeleeFighter>();
            player = FindAnyObjectByType<PlayerController>();
        }

        private void Start()
        {
            meleeFighter.OnAttack += (target) =>
            {
                var strikeSound = meleeFighter.CurrAttack?.StrikeSound;
                if (strikeSound != null)
                    PlaySfx(strikeSound);
            };

            meleeFighter.OnGotHit += (MeleeFighter attacker, Vector3 hitPoint, float hittingTime, bool isBlockedHit) =>
            {
                if (attacker?.CurrAttack == null) return;

                var attack = attacker.CurrAttack;

                // Play Sfx
                AudioClip hitSound = meleeFighter.IsBlocking ? attack.BlockedHitSound : attack.HitSound;

                if (meleeFighter.IsBlocking)
                    PlaySfx(attack.BlockedHitSound);
                else if(attack.hitSounds.Count > 0)
                {
                    var audio = attack.hitSounds[Random.Range(0, attack.hitSounds.Count)];
                    PlaySfx(audio);
                }

                if (!meleeFighter.IsBlocking && attack.reactionSounds.Count > 0)
                {
                    var audio = attack.reactionSounds[Random.Range(0, attack.reactionSounds.Count)];
                    PlaySfx(audio);
                }

                // Play Vfx
                StartCoroutine(PlayVfx(attacker, hitPoint, hittingTime));
            };

            //meleeFighter.OnWeaponEquipAction += (WeaponData weaponData) =>
            //{
            //    if (!playEquipSound) return;
            //    var equipSound = weaponData.WeaponEquipSound;
            //    if (equipSound != null)
            //        PlaySfx(equipSound);
            //};

            //meleeFighter.OnWeaponUnEquipAction += (WeaponData weaponData) =>
            //{
            //    if (!playUnEquipSound) return;
            //    var unEquipSound = weaponData?.WeaponUnEquipSound;
            //    if (unEquipSound != null)
            //        PlaySfx(unEquipSound);
            //};

            meleeFighter.OnEnableHit += (MeleeWeaponObject handler) => StartCoroutine(EnableTrail(handler));
        }

        void PlaySfx(AudioClip clip)
        {
            if (clip == null || combatAudioSource == null) return;

            combatAudioSource.PlayOneShot(clip);
        }

        IEnumerator PlayVfx(MeleeFighter attacker, Vector3 hitPoint, float hittingTime)
        {
            if (attacker == null || attacker.CurrAttack == null)
                yield break;

            var curAttack = attacker.CurrAttack;
            if (hitPoint == Vector3.zero && hittingTime >= 0)
            {
                yield return new WaitForSeconds(hittingTime);
                hitPoint = meleeFighter.GetHitPoint(attacker);
            }

            if (player != null && player.OnStartCameraShake != null)
            {
                player.OnStartCameraShake.Invoke(curAttack.CameraShakeAmount, curAttack.CameraShakeDuration);
            }

            var hitEffect = meleeFighter.IsBlocking ? attacker.CurrAttack.BlockedHitEffect : attacker.CurrAttack.HitEffect;
            if (hitEffect == null)
                yield break;
            var vfxObj = Instantiate(hitEffect, hitPoint, Quaternion.identity);
            vfxObj.SetActive(false);
            vfxObj.transform.position = hitPoint;
            vfxObj.SetActive(true);
            Destroy(vfxObj, 1.5f);
        }

        IEnumerator EnableTrail(MeleeWeaponObject weapon)
        {
            if (weapon?.trail == null) yield break;

            weapon.trail.gameObject.SetActive(true);
            var impactEndTime = meleeFighter.CurrAttack.ImpactEndTime;
            float timer = 0;
            while (timer < impactEndTime)
            {
                if (meleeFighter.State != FighterState.Attacking)
                    break;

                timer += Time.deltaTime;
                yield return null;
            }
            weapon.trail.gameObject.SetActive(false);
        }
    }
}