//-----------------------------------------------------------------------
// <copyright file="SetMediaToImageViewer.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 17 2022</date>
//-----------------------------------------------------------------------


using UnityEngine;

[RequireComponent(typeof(ImageViewer))]
public class SetMediaToImageViewer : MonoBehaviour
{
    [SerializeField] private ImageViewer imageViewer;

    [SerializeField] private APanel imageViewerPanel;

    public void OpenImageMediaPanel(ImageMedia media)
    {
        Set(media);
#if UNITY_EDITOR
        name = "ImageViewer: " + media.Title;
#endif // UNITY_EDITOR

        imageViewerPanel.Open();
    }

    private void Set(ImageMedia media)
    {
        imageViewer.HeaderTitle = media.Title;
        imageViewer.Preview = media.Preview;
        imageViewer.Description = media.Description;
        imageViewer.GifData = media.GifData;
    }
}