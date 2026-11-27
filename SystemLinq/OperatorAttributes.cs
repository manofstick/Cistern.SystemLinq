namespace Cistern.SystemLinq;

using System;

// read by Cistern.SystemLinq.Generators, which writes an operator's plumbing (PLAN.md, "Generator and chain protocol")

// on an operator's static class, which holds its Node, Push and Pull
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
internal sealed class OperatorAttribute : Attribute;

// the node field holding the operator's source
[AttributeUsage(AttributeTargets.Field)]
internal sealed class SourceAttribute : Attribute;

// a node field copied into the operator's Push and Pull
[AttributeUsage(AttributeTargets.Field)]
internal sealed class PropagateAttribute : Attribute;
