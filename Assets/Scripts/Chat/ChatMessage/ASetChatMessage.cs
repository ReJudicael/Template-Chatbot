//-----------------------------------------------------------------------
// <copyright file="ASetChatMessage.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Fri Oct 28 2022</date>
//-----------------------------------------------------------------------


using DG.Tweening;
using UnityEngine;

public abstract class ASetChatMessage<T> : MonoBehaviour
    where T : AChatMessage
{
    [SerializeField] protected T chatMessage;
    public T ChatMessage => chatMessage;
    
    protected Character character;
    public Character Character => character;
    
    private Tween scaleAnimation;

    public void OnDestroy()
    {
        scaleAnimation?.Complete();
    }

    protected void ExecuteAnimationAppear(float durationAppearAnimation)
    {
        if (chatMessage.AnimationScaleTransform != null)
            scaleAnimation = chatMessage.AnimationScaleTransform.DOScale(Vector3.zero, durationAppearAnimation).From()
                .SetEase(Ease.OutExpo);
    }
}