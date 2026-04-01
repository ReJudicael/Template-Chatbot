//-----------------------------------------------------------------------
// <copyright file="GenerateRoutes.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 17 2022</date>
//-----------------------------------------------------------------------


using System.Collections.Generic;
using System.Linq;
using TAVU;
using UnityEngine;

public class RoutesManager : MonoBehaviour
{
    [SerializeField] private SetRouteContentToChatBrief chatBriefPrefab;

    [SerializeField] private SetRouteContentToBagCategoryGroup bagCategoryGroupPrefab;

    [SerializeField] private Transform parentChatBrief;

    [SerializeField] private Transform parentBagCategoryGroup;

    private readonly List<SetRouteContentToChatBrief> setRouteContentToChatBriefs = new();

    private bool isGenerated;

    private ListRoutes listRoutes;
    private List<SetRouteContentToBagCategoryGroup> setRouteContentToBagCategoryGroups = new();

    private void Awake()
    {
        listRoutes = GameManager.Instance.ListRoutes;
        Generate();
    }

    private void Generate()
    {
        foreach (var route in listRoutes.Routes)
        {
            route.Load();

            var newChatBrief = Instantiate(chatBriefPrefab, parentChatBrief);
            newChatBrief.Set(route);

            if (!route.IsFinish)
                setRouteContentToChatBriefs.Add(newChatBrief);

            if (route.MediasCount > 0)
            {
                var newBagCategoryGroup = Instantiate(bagCategoryGroupPrefab, parentBagCategoryGroup);
                newBagCategoryGroup.Set(route);
                setRouteContentToBagCategoryGroups.Add(newBagCategoryGroup);
            }
        }

        OrderChatBriefByDistance();
        OrderBagCategoryByDistanceAndActualize();

        isGenerated = true;
    }

    // Reference: Canvas/SafeArea/BagpackPage APanel.onOpenPanel
    public void ActualizeBag()
    {
        if (!isGenerated) return;

        OrderBagCategoryByDistanceAndActualize();
    }

    private void OrderBagCategoryByDistanceAndActualize()
    {
        setRouteContentToBagCategoryGroups = setRouteContentToBagCategoryGroups
            .OrderByDescending(x => x.Route.LocationIsValid)
            .ThenBy(x => x.Route.DistanceInMeters)
            .ToList();

        for (var i = 0; i < setRouteContentToBagCategoryGroups.Count; ++i)
        {
            setRouteContentToBagCategoryGroups[i].transform.SetSiblingIndex(i);
            setRouteContentToBagCategoryGroups[i].Actualize();
        }
    }

    // Reference: Canvas/SafeArea/MainChatBriefPage APanel.onOpenPanel
    public void ActualizeChatBrief()
    {
        if (!isGenerated) return;

        foreach (var chatBrief in setRouteContentToChatBriefs)
            chatBrief.Actualize();

        setRouteContentToChatBriefs.RemoveAll(x => x.IsFinish);
    }

    // Reference: Canvas/SafeArea/MainChatBriefPage UpdateUserLocation.OnLocationUpdate
    public void ComputeDistanceBetweenUserLocationAndRouteLocation(Location userLocation)
    {
        if (!isGenerated) return;

        foreach (var route in listRoutes.Routes.Where(x => x.LocationIsValid))
            route.ComputeDistanceBetweenUserLocationAndRouteLocation(userLocation);

        OrderChatBriefByDistance();
    }

    private void OrderChatBriefByDistance()
    {
        var chatBriefs = setRouteContentToChatBriefs.Where(x => x.Route.DistanceInMeters.HasValue)
            .OrderBy(x => x.Route.DistanceInMeters).ToList();
        for (var i = 0; i < chatBriefs.Count; ++i)
        {
            chatBriefs[i].transform.SetSiblingIndex(i);
            chatBriefs[i].ActualizeDistanceBetweenLocations();
        }
    }
}