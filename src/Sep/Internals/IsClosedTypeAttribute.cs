#if !NET11_0_OR_GREATER
using System.ComponentModel;

namespace System.Runtime.CompilerServices;

[EditorBrowsable(EditorBrowsableState.Never)]
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
sealed class IsClosedTypeAttribute : Attribute
{
    public Type[]? DerivedTypes { get; set; }
}
#endif
