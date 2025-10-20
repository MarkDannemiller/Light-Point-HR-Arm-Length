//  Copyright (c) 2021-present amlovey
//  
using UnityEditor;
using UnityEngine;

namespace Yade.Editor
{
    public class AssetWatcher : AssetPostprocessor
    {
        public static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets, string[] movedAssets, string[] movedFromAssetPaths)
        {
            var openedWindows = Resources.FindObjectsOfTypeAll<YadeEditor>();

            // Save, Redo or Revert Change in git will marked as 'imported' asset
            // We don't need to handle move and move from because it already works
            //
            foreach (var item in importedAssets)
            {
                UpdateWindow(openedWindows, item);
            }

            foreach (var item in deletedAssets)
            {
                RemoveWindow(openedWindows, item);
            }
        }

        private static void UpdateWindow(YadeEditor[] openedWindows, string path)
        {
            var id = AssetDatabase.AssetPathToGUID(path);
            foreach (var item in openedWindows)
            {
                if (item.assetGuid == id)
                {
                    item.UpdateUIByData(id);
                }
            }
        }

        private static void RemoveWindow(YadeEditor[] openedWindows, string path)
        {
            var id = AssetDatabase.AssetPathToGUID(path);
            foreach (var item in openedWindows)
            {
                if (item.assetGuid == id)
                {
                    item.Close();
                    break;
                }    
            }
        }
    }
}