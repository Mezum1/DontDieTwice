using UnityEngine;
using System.Collections.Generic;

public class GhostReplay : MonoBehaviour
{
    private List<RunRecorder.Snapshot> snapshots;

    private float startTime;

    private GhostShoot ghostShoot;

    private void Awake()
    {
        SpriteRenderer sr =
            GetComponent<SpriteRenderer>();

        if (sr != null)
        {
            sr.color =
                new Color(
                    0.2f,
                    0.6f,
                    1f,
                    0.5f
                );
        }

        ghostShoot =
            GetComponent<GhostShoot>();

        if (ghostShoot == null)
        {
            Debug.LogError(
                "GhostReplay: GhostShoot не знайдений на Ghost!"
            );
        }
    }

    public void StartReplay(
        List<RunRecorder.Snapshot> recordedSnapshots,
        List<float> recordedShotTimes)
    {
        snapshots =
            recordedSnapshots;

        startTime =
            Time.time;

        if (ghostShoot != null)
        {
            ghostShoot.StartShooting(
                recordedShotTimes,
                startTime
            );
        }

        if (snapshots != null &&
            snapshots.Count > 0)
        {
            transform.position =
                snapshots[0].position;

            transform.rotation =
                Quaternion.Euler(
                    0f,
                    0f,
                    snapshots[0].rotation
                );
        }

        Debug.Log(
            "GhostReplay: STARTED | SNAPSHOTS = " +
            (snapshots != null
                ? snapshots.Count
                : 0) +
            " | SHOTS = " +
            (recordedShotTimes != null
                ? recordedShotTimes.Count
                : 0)
        );
    }

    private void Update()
    {
        if (snapshots == null ||
            snapshots.Count < 2)
        {
            return;
        }

        float currentTime =
            Time.time -
            startTime;

        if (currentTime >=
            snapshots[snapshots.Count - 1].time)
        {
            transform.position =
                snapshots[
                    snapshots.Count - 1
                ].position;

            transform.rotation =
                Quaternion.Euler(
                    0f,
                    0f,
                    snapshots[
                        snapshots.Count - 1
                    ].rotation
                );

            return;
        }

        int index = 0;

        for (
            int i = 0;
            i < snapshots.Count - 1;
            i++
        )
        {
            if (
                snapshots[i + 1].time >=
                currentTime
            )
            {
                index = i;
                break;
            }
        }

        RunRecorder.Snapshot previous =
            snapshots[index];

        RunRecorder.Snapshot next =
            snapshots[index + 1];

        float t =
            Mathf.InverseLerp(
                previous.time,
                next.time,
                currentTime
            );

        transform.position =
            Vector3.Lerp(
                previous.position,
                next.position,
                t
            );

        float rotation =
            Mathf.LerpAngle(
                previous.rotation,
                next.rotation,
                t
            );

        transform.rotation =
            Quaternion.Euler(
                0f,
                0f,
                rotation
            );
    }
}

