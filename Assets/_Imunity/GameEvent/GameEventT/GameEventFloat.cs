//-----------------------------------------------------------------------
// <copyright file="GameEventFloat.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 17 2022</date>
//-----------------------------------------------------------------------


using UnityEngine;

namespace Imunity.Internal
{
    [CreateAssetMenu(fileName = "Game Event Float", menuName = "Imunity/Game Event/Game Event Float")]
    public class GameEventFloat : GameEventT<GameEventListenerFloat>
    {
        public void Raise(float value)
        {
            for (int i = m_Listeners.Count - 1; i >= 0; --i)
                m_Listeners[i].OnEventRaised(value);
        }
    }
}
