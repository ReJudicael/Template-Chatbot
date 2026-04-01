//-----------------------------------------------------------------------
// <copyright file="GameEventListenerVoid.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 17 2022</date>
//-----------------------------------------------------------------------


using UnityEngine;
using UnityEngine.Events;

namespace Imunity.Internal
{
    [AddComponentMenu("Imunity/Game Event Listener/Game Event Listener Void")]
    public class GameEventListenerVoid : GameEventListener
    {
        public GameEventVoid GameEvent;
        public UnityEvent Response;

        private void OnEnable()
        {
            GameEvent.RegisterListener(this);
        }

        private void OnDisable()
        {
            GameEvent.UnregisterListener(this);
        }

        public void OnEventRaised()
        {
            Response.Invoke();
        }
    }
}
