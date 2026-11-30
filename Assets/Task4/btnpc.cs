using UnityEngine;
using System;
using System.Collections.Generic;

public enum Nodestate {  Running, Succeeded, Fail };


public abstract class Btnode
{
    public abstract Nodestate Evaluate(); 
}

public class Selector : Btnode
{
    private List<Btnode> children;
    public Selector (List<Btnode> children) => this.children = children;

    public override Nodestate Evaluate()
    {
        foreach (Btnode child in children)
        {
            Nodestate result = child.Evaluate();
            if (result != Nodestate.Fail) return result;
        }
        return Nodestate.Fail;
    }
}

public class Sequence : Btnode
{
    private List<Btnode> children;
    public Sequence(List<Btnode> children) => this.children=children;

    public override Nodestate Evaluate()
    {
            foreach (Btnode child in children)
        {
            Nodestate result = child.Evaluate();
            if (result != Nodestate.Succeeded) return result;
        }
            return Nodestate.Succeeded;
    }
}

public class Inverter : Btnode
{
    public Btnode child;
    public Inverter (Btnode child) => this.child = child;
}