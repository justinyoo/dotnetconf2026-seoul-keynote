GateState gate = new Open();
string status = gate switch
{
    Open   => "open",
    // Locked => "locked",
};
Console.WriteLine($"Gate: {status}");

public closed record class GateState;
public sealed record class Open : GateState;
public sealed record class Locked : GateState;