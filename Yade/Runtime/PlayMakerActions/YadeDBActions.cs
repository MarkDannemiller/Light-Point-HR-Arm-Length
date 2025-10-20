//  Copyright (c) 2022-present amlovey
//  
#if PLAYMAKER
using HutongGames.PlayMaker;

namespace Yade.Runtime.PlayMaker
{
    [ActionCategory("Yade Sheet")]
    [Tooltip("Query cell by index using YadeDB")]
    public class YadeDBQueryCellByIndex : FsmStateAction
    {
        public FsmInt rowIndex;
        public FsmInt columnIndex;
        public FsmString sheetName;
        public FsmString dbName = YadeDB.DefaultDB;

        [UIHint(UIHint.Variable)]
        public FsmObject cell;

        public override void OnEnter()
        {
            if (cell.Value == null)
            {
                cell.Value = new FsmCell();
            }

            (cell.Value as FsmCell).Value = YadeDB.Q(sheetName.Value, rowIndex.Value, columnIndex.Value, dbName.Value);
            Finish();
        }
    }

    [ActionCategory("Yade Sheet")]
    [Tooltip("Query cell by alpha index using YadeDB")]
    public class YadeDBQueryCellByAlphaIndex : FsmStateAction
    {
        public FsmString alphaIndex;
        public FsmString sheetName;
        public FsmString dbName = YadeDB.DefaultDB;

        [UIHint(UIHint.Variable)]
        public FsmObject cell;

        public override void OnEnter()
        {
            if (cell.Value == null)
            {
                cell.Value = new FsmCell();
            }

            (cell.Value as FsmCell).Value = YadeDB.Q(sheetName.Value, alphaIndex.Value, dbName.Value);
            Finish();
        }
    }
}
#endif