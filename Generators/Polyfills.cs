namespace System.Runtime.CompilerServices;

// netstandard2.0 lacks it; the compiler binds init accessors, and so records, to it by name
internal static class IsExternalInit { }
