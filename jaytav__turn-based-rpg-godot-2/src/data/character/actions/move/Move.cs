using Godot;
using Godot.Collections;

public partial class Move : Action
{
    public override void DoAction(ActionContext context)
    {
        context.Character.Position = context.Positions[context.Positions.Count - 1];
    }

    public override Dictionary<string, int> Cost(ActionContext context)
    {
        Dictionary<string, int> cost = new();

        float distance = 0f;
        Vector3 fromPosition = context.Character.Position;

        foreach (Vector3 toPosition in context.Positions)
        {
            distance += fromPosition.DistanceTo(toPosition);
            fromPosition = toPosition;
        }

        cost["MovementPoints"] = Mathf.FloorToInt(distance);

        return cost;
    }
}
