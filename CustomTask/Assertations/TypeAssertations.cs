using System;

namespace CustomTask.Assertations
{
    internal abstract class TypeAssertations
    {
        protected bool TypeEqual(Type t1, Type t2) => t1 == t2 || t1.FullName == t2.FullName;
        protected bool TypeNotEqual(Type t1, Type t2) => !TypeEqual(t1, t2);
    }
}