using Godot;
using Godot.Collections;

public abstract partial class Action : Resource
{
    public void TryDoAction(ActionContext context)
    {
        if (!CanDoAction(context))
        {
            return;
        }

        // do action
        DoAction(context);
    }

    public bool CanDoAction(ActionContext context)
    {
        Dictionary<string, int> cost = Cost(context);

        foreach (string costKey in cost.Keys)
        {
            if (!context.Character.Stats.ContainsKey(costKey))
            {
                GD.Print($"Character failed action, doesn't have stat ({costKey})");
                return false;
            }

            if (cost[costKey] > context.Character.Stats[costKey].Value)
            {
                GD.Print($"Character failed action, stat ({costKey}) costs too much ({cost[costKey]})");
                return false;
            }
        }

        return true;
    }

    public virtual Dictionary<string, int> Cost(ActionContext context)
    {
        return new();
    }

    public abstract void DoAction(ActionContext context);
}
