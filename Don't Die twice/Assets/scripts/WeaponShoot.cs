using UnityEngine;

public class WeaponShoot : MonoBehaviour
{
    private AudioSource shootAudioSource;
    private AudioSource reloadAudioSource;
    private AudioSource insertAudioSource;

    private void Awake()
    {
        // =========================
        // SHOOT SOUND
        // =========================

        shootAudioSource = GetComponent<AudioSource>();

        // =========================
        // RELOAD EJECT SOUND
        // =========================

        Transform reloadAudio =
            FindChildRecursive(
                transform,
                "ReloadAudioSource"
            );

        if (reloadAudio != null)
        {
            reloadAudioSource =
                reloadAudio.GetComponent<AudioSource>();
        }

        // =========================
        // MAGAZINE INSERT SOUND
        // =========================

        Transform insertAudio =
            FindChildRecursive(
                transform,
                "InsertAudioSource"
            );

        if (insertAudio != null)
        {
            insertAudioSource =
                insertAudio.GetComponent<AudioSource>();
        }

        // =========================
        // DEBUG
        // =========================

        if (reloadAudioSource == null)
        {
            Debug.LogError(
                "WeaponShoot: ReloadAudioSource not found on " +
                gameObject.name
            );
        }

        if (insertAudioSource == null)
        {
            Debug.LogError(
                "WeaponShoot: InsertAudioSource not found on " +
                gameObject.name
            );
        }
    }

    // =========================
    // FIND CHILD RECURSIVELY
    // =========================

    private Transform FindChildRecursive(
        Transform parent,
        string childName
    )
    {
        foreach (Transform child in parent)
        {
            if (child.name == childName)
                return child;

            Transform result =
                FindChildRecursive(
                    child,
                    childName
                );

            if (result != null)
                return result;
        }

        return null;
    }

    // =========================
    // SHOOT
    // =========================

    public void PlayShootSound()
    {
        if (shootAudioSource == null)
            return;

        if (shootAudioSource.clip == null)
            return;

        shootAudioSource.PlayOneShot(
            shootAudioSource.clip
        );
    }

    // =========================
    // RELOAD EJECT
    // =========================

    public void PlayReloadSound()
    {
        if (reloadAudioSource == null)
            return;

        if (reloadAudioSource.clip == null)
            return;

        reloadAudioSource.PlayOneShot(
            reloadAudioSource.clip
        );
    }

    // =========================
    // INSERT MAGAZINE
    // =========================

    public void PlayInsertSound()
    {
        if (insertAudioSource == null)
            return;

        if (insertAudioSource.clip == null)
            return;

        insertAudioSource.PlayOneShot(
            insertAudioSource.clip
        );
    }
}



