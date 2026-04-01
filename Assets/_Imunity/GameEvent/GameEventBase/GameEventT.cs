//-----------------------------------------------------------------------
// <copyright file="GameEventT.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 17 2022</date>
//-----------------------------------------------------------------------


using System.Collections.Generic;
using UnityEngine;

namespace Imunity.Internal
{
    public abstract class GameEventT<T> : ScriptableObject
        where T : GameEventListener
    {
        protected readonly List<T> m_Listeners = new List<T>();

        public void RegisterListener(T listener)
        {
            m_Listeners.Add(listener);
        }

        public void UnregisterListener(T listener)
        {
            m_Listeners.Remove(listener);
        }
    }
}
