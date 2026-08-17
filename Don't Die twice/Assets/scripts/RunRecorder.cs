using System.Collections.Generic;
using UnityEngine;

public class RunRecorder : MonoBehaviour
{
    [System.Serializable]
    public class Snapshot
    {
        public Vector3 position;
        public float rotation;
        public float time;
    }

    public List<Snapshot> snapshots =
        new List<Snapshot>();

    public List<float> shotTimes =
        new List<float>();

    public List<float> fireballTimes =
        new List<float>();

    [SerializeField]
    private float recordInterval = 0.02f;

    private float startTime;
    private float nextRecordTime;

    private void Start()
    {
        startTime =
            Time.time;

        nextRecordTime = 0f;
    }

    private void Update()
    {
        float currentTime =
            Time.time - startTime;

        if (currentTime < nextRecordTime)
            return;

        Snapshot snapshot =
            new Snapshot();

        snapshot.position =
            transform.position;

        snapshot.rotation =
            transform.eulerAngles.z;

        snapshot.time =
            currentTime;

        snapshots.Add(snapshot);

        nextRecordTime +=
            recordInterval;
    }

    public void RecordShot()
    {
        shotTimes.Add(
            Time.time - startTime
        );
    }

    public void RecordFireball()
    {
        fireballTimes.Add(
            Time.time - startTime
        );

        Debug.Log(
            "RunRecorder: FIREBALL RECORDED"
        );
    }
}