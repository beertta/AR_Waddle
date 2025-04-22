using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ImageTrackedSpawner : MonoBehaviour
{
    public ARTrackedImageManager trackedImageManager;
    public GameObject personajePrefab;

    private Dictionary<string, GameObject> spawnedPersonajes = new Dictionary<string, GameObject>();

    void OnEnable()
    {
        trackedImageManager.trackedImagesChanged += OnTrackedImagesChanged;
    }

    void OnDisable()
    {
        trackedImageManager.trackedImagesChanged -= OnTrackedImagesChanged;
    }

    void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs eventArgs)
    {
        foreach (var trackedImage in eventArgs.added)
        {
            SpawnPersonaje(trackedImage);
        }

        foreach (var trackedImage in eventArgs.updated)
        {
            UpdatePersonaje(trackedImage);
        }
    }

    private void SpawnPersonaje(ARTrackedImage trackedImage)
    {
        string imageName = trackedImage.referenceImage.name;

        if (!spawnedPersonajes.ContainsKey(imageName))
        {
            GameObject personaje = Instantiate(personajePrefab, trackedImage.transform.position, trackedImage.transform.rotation);
            personaje.transform.parent = trackedImage.transform;
            personaje.tag = "Personaje";  // Para interacción como disparo
            spawnedPersonajes[imageName] = personaje;
        }
    }

    private void UpdatePersonaje(ARTrackedImage trackedImage)
    {
        string imageName = trackedImage.referenceImage.name;

        if (spawnedPersonajes.ContainsKey(imageName))
        {
            GameObject personaje = spawnedPersonajes[imageName];
            personaje.SetActive(trackedImage.trackingState == TrackingState.Tracking);
        }
    }
}
