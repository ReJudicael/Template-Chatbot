//-----------------------------------------------------------------------
// <copyright file="SetRouteContentToBagCategoryGroup.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 17 2022</date>
//-----------------------------------------------------------------------


using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BagCategoryGroup))]
public class SetRouteContentToBagCategoryGroup : MonoBehaviour
{
    [SerializeField] private BagCategoryGroup bagCategoryGroup;

    private readonly List<SetMediaContentToBagCellItem> setMediaContentToBagCellItems = new();
    public Route Route { get; private set; }

    public void Set(Route r)
    {
        Route = r;

#if UNITY_EDITOR
        name = Route.By;
#endif // UNITY_EDITOR

        bagCategoryGroup.CategoryName = Route.By;

        foreach (var media in Route.Medias)
        {
            media.Load();

            var bagCellItem = Instantiate(bagCategoryGroup.SetMediaContentToBagCellItemPrefab,
                bagCategoryGroup.ItemsParent);
            bagCellItem.Set(media);

            if (!media.Unlocked)
                setMediaContentToBagCellItems.Add(bagCellItem);
        }

        ActualizeCount();
    }

    public void Actualize()
    {
        var newUnlockedBagCellItem =
            setMediaContentToBagCellItems.FindAll(x => x.BagCellItem.Unlocked != x.Media.Unlocked);

        foreach (var bagCellItem in newUnlockedBagCellItem)
            bagCellItem.Actualize();

        setMediaContentToBagCellItems.RemoveAll(x => x.BagCellItem.Unlocked);
        ActualizeCount();
    }

    private void ActualizeCount()
    {
        bagCategoryGroup.CategoryCount = $"{Route.MediasUnlockedCount} / {Route.MediasCount}";
    }
}