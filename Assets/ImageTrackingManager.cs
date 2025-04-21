using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;

public class ImageTracker : MonoBehaviour
{
    public ARTrackedImageManager trackedImageManager;
    public GameObject moleHolePrefab;

    void OnEnable()
    {
        trackedImageManager.trackedImagesChanged += OnImagesChanged;
    }

    void OnDisable()
    {
        trackedImageManager.trackedImagesChanged -= OnImagesChanged;
    }

    void OnImagesChanged(ARTrackedImagesChangedEventArgs args)
    {
        foreach (var image in args.added)
        {
            GameObject moleHole = Instantiate(moleHolePrefab, image.transform.position, image.transform.rotation);
            moleHole.transform.SetParent(image.transform);
            Mole moleScript = moleHole.GetComponent<Mole>();
            MoleManager.Instance.RegisterMole(moleScript);
        }
    }
}
