//-----------------------------------------------------------------------
// <copyright file="Splashscreen.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 17 2022</date>
//-----------------------------------------------------------------------


using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CanvasGroup))]
public class Splashscreen : MonoBehaviour
{
    [SerializeField] private CanvasGroup cg;

    [SerializeField] private float durationFadeIn;

    [SerializeField] private float durationDelayAfterLoadingNextScene;

    [SerializeField] private float durationFadeOut;

    [SerializeField] private int nextSceneIndex = 1;

    private void Start()
    {
        cg.alpha = 0f;
        cg.DOFade(1f, durationFadeIn).OnComplete(() =>
        {
            SceneManager.LoadSceneAsync(nextSceneIndex, LoadSceneMode.Additive).completed += _ =>
            {
                DOVirtual.DelayedCall(durationDelayAfterLoadingNextScene,
                    () =>
                    {
                        cg.DOFade(0f, durationFadeOut).OnComplete(() =>
                        {
                            SceneManager.UnloadSceneAsync(SceneManager.GetActiveScene());
                        });
                    });
            };
        });
    }
}