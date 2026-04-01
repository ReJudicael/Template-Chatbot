//-----------------------------------------------------------------------
// <copyright file="OpenChatPage.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Wed Oct 19 2022</date>
//-----------------------------------------------------------------------


using UnityEngine;

[RequireComponent(typeof(APanel))]
public class OpenChatPage : MonoBehaviour
{
    [SerializeField] private APanel panelMainChatBriefPage;
    [SerializeField] private APanel panelChatPage;

    [SerializeField] private SetHeader header;
    [SerializeField] private ChatMapper chatMapper;

    public void OpenChat(Route route)
    {
        header.SetRouteData(route);
        panelMainChatBriefPage.GoToScreen(panelChatPage);

        chatMapper.InitializeChat(route);
    }
}