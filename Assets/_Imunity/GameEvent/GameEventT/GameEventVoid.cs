//-----------------------------------------------------------------------
// <copyright file="GameEventVoid.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 17 2022</date>
//-----------------------------------------------------------------------


using UnityEngine;

namespace Imunity.Internal
{
    [CreateAssetMenu(fileName = "Game Event Void", menuName = "Imunity/Game Event/Game Event Void")]
    public class GameEventVoid : GameEventT<GameEventListenerVoid>
    {
        public void Raise()
        {
            for (int i = m_Listeners.Count - 1; i >= 0; --i)
                m_Listeners[i].OnEventRaised();
        }
    }
}
