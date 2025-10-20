//  Copyright (c) 2020-present amlovey
//  
using UnityEngine.UIElements;
using Yade.Runtime;

namespace Yade.Editor
{
    public partial class YadeSheet
    {
        private void BuildContextMenu(ContextualMenuPopulateEvent evt)
        {
            if (IsClickedOnSelectedCells(evt))
            {
                BuildCellsContextMenu(evt);
                return;
            }

            if (IsClickedOnHeaders(evt))
            {
                BuildHeaderContextMenu(evt);
                return;
            }

            evt.PreventDefault();
            evt.StopImmediatePropagation();
        }

        private void BuildHeaderContextMenu(ContextualMenuPopulateEvent evt)
        {
            AddShowHeaderAction(evt, "Show Data Type Header", VisualHeaderType.DataType);
            AddShowHeaderAction(evt, "Show Field Header", VisualHeaderType.Field);
            AddShowHeaderAction(evt, "Show Alias Header", VisualHeaderType.Alias);
        }

        private void AddShowHeaderAction(ContextualMenuPopulateEvent evt, string name, VisualHeaderType type)
        {
            var visible = this.state.IsVisualHeaderVisible(type);
            evt.menu.AppendAction(
                name,
                a => OnVisualHeaderChange(type, !visible),
                visible ? DropdownMenuAction.Status.Checked : DropdownMenuAction.Status.Normal
            );
        }

        private void OnVisualHeaderChange(VisualHeaderType type, bool visible)
        {
            this.state.SetVisualHeaderVisible(type, visible);
            this.state.fixedHeaderHeight += visible ? Row.DEFAULT_HEIGHT : -Row.DEFAULT_HEIGHT;
            this.UpdateUIBaseOnState();
        }

        private void BuildCellsContextMenu(ContextualMenuPopulateEvent evt)
        {
            bool hasExtraSelection = this.state.extraSelectedRanges.Count > 0;
            if (!hasExtraSelection)
            {
                evt.menu.AppendAction("Cut", a => OnContextMenuClick("cut"), DropdownMenuAction.AlwaysEnabled);
                evt.menu.AppendAction("Copy", a => OnContextMenuClick("copy"), DropdownMenuAction.AlwaysEnabled);
                if (IsPasteEnabled())
                {
                    evt.menu.AppendAction("Paste", a => OnContextMenuClick("paste"), DropdownMenuAction.AlwaysEnabled);
                }
            }

            if (ShowPingInUnity())
            {
                evt.menu.AppendSeparator();
                evt.menu.AppendAction("Locate in Project", a => OnContextMenuClick("ping"), DropdownMenuAction.AlwaysEnabled);
            }

            if (!hasExtraSelection)
            {
                evt.menu.AppendSeparator();
                evt.menu.AppendAction("Add Row", a => OnContextMenuClick("addrow"), DropdownMenuAction.AlwaysEnabled);
                evt.menu.AppendAction("Add Column", a => OnContextMenuClick("addcolumn"), DropdownMenuAction.AlwaysEnabled);
                evt.menu.AppendSeparator();
            }

            evt.menu.AppendAction("Delete Row", a => OnContextMenuClick("deleterow"), DropdownMenuAction.AlwaysEnabled);
            evt.menu.AppendAction("Delete Column", a => OnContextMenuClick("deletecolumn"), DropdownMenuAction.AlwaysEnabled);
            evt.menu.AppendSeparator();
            evt.menu.AppendAction("Clear Contents", a => OnContextMenuClick("delete"), DropdownMenuAction.AlwaysEnabled);
        }

        private bool IsPasteEnabled()
        {
            var clipboardData = Utilities.GetClipboardData();
            if (!string.IsNullOrWhiteSpace(clipboardData))
            {
                return true;
            }
            else
            {
                return !this.state.copyFromRange.Equals(CellRange.None);
            }
        }

        private bool ShowPingInUnity()
        {
            bool allAreUnityObjects = true;
            this.state.selectedRange.ForEach((row, column) =>
            {
                var cell = this.state.GetCell(row, column);
                if (cell != null)
                {
                    allAreUnityObjects = allAreUnityObjects && cell.HasUnityObject();
                }
                else
                {
                    allAreUnityObjects = false;
                }
            });
            return allAreUnityObjects;
        }

        private void OnContextMenuClick(string key)
        {
            switch (key)
            {
                case "addrow":
                    this.AddRow();
                    break;
                case "addcolumn":
                    this.AddColumn();
                    break;
                case "delete":
                    this.DeleteSelectedCells();
                    break;
                case "deleterow":
                    this.DeleteSelectedRows();
                    break;
                case "deletecolumn":
                    this.DeleteSelectedColumns();
                    break;
                case "copy":
                    this.Copy();
                    break;
                case "paste":
                    this.Paste();
                    break;
                case "cut":
                    this.Cut();
                    break;
                case "ping":
                    PingSelectedInProjectWindow();
                    break;
            }
        }

        private bool IsClickedOnHeaders(ContextualMenuPopulateEvent evt)
        {
            return (evt.mousePosition.y < this.state.fixedHeaderHeight + Row.DEFAULT_HEIGHT)
                && (evt.mousePosition.x > this.state.fixedIndexWidth);
        }

        private bool IsClickedOnSelectedCells(ContextualMenuPopulateEvent evt)
        {
            var offsetY = evt.mousePosition.y - this.state.fixedHeaderHeight;
            var offsetX = evt.mousePosition.x - this.state.fixedIndexWidth;
            CellRange selectedRange = this.state.selectedRange;

            var sRect = this.state.GetCellRectByRange(selectedRange);
            return sRect.IsXYInRect(offsetX, offsetY - Row.DEFAULT_HEIGHT);
        }
    }
}