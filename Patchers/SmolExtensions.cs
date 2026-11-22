using HarmonyLib;

using HutongGames.PlayMaker;

using System;
using System.ComponentModel;
using System.Reflection;

using UnityEngine;

namespace Smol_Randomizer.Patchers
{
    public static class SmolExtensions
    {
        extension(float f)
        {
            /// <summary>Gets the absolute value of the given <see langword="float" /></summary>
            /// <returns>Returns the absolute value of the <see langword="float" /></returns>
            public float Abs() => f > 0f ? f : f * -1f;
        }

        extension(Transform transform)
        {
            /// <summary>Gets the absolute x value of the transform scale</summary>
            /// <returns>Returns the absolute value of localScale.x</returns>
            public float GetAbsScaleX()
                => transform.localScale.x > 0f ? transform.localScale.x : transform.localScale.x * -1;

            /// <summary>Gets the absolute y value of the transform scale</summary>
            /// <returns>Returns the absolute value of localScale.y</returns>
            public float GetAbsScaleY()
                => transform.localScale.y > 0f ? transform.localScale.y : transform.localScale.y * -1;

            /// <summary>Gets the absolute z value of the transform scale</summary>
            /// <returns>Returns the absolute value of localScale.z</returns>
            public float GetAbsScaleZ()
                => transform.localScale.z > 0f ? transform.localScale.z : transform.localScale.z * -1;

            /// <summary>Gets the absolute value of the transform scale</summary>
            /// <returns>Returns the absolute value of localScale</returns>
            public Vector3 GetAbsScale()
                => transform.localScale.Abs();

            /// <summary>Gets the absolute x value of the transform scale from a global standpoint</summary>
            /// <returns>Returns the absolute value of lossyScale.x</returns>
            public float GetAbsLossyScaleX()
                => transform.lossyScale.x > 0f ? transform.lossyScale.x : transform.lossyScale.x * -1;

            /// <summary>Gets the absolute y value of the transform scale from a global standpoint</summary>
            /// <returns>Returns the absolute value of lossyScale.y</returns>
            public float GetAbsLossyScaleY()
                => transform.lossyScale.y > 0f ? transform.lossyScale.y : transform.lossyScale.y * -1;

            /// <summary>Gets the absolute z value of the transform scale from a global standpoint</summary>
            /// <returns>Returns the absolute value of lossyScale.z</returns>
            public float GetAbsLossyScaleZ()
                => transform.lossyScale.z > 0f ? transform.lossyScale.z : transform.lossyScale.z * -1;

            /// <summary>Gets the absolute value of the transform scale from a global standpoint</summary>
            /// <returns>Returns the absolute value of lossyScale</returns>
            public Vector3 GetAbsLossyScale()
                => transform.lossyScale.Abs();

            /// <summary>Gets an <see cref="Array" /> of children of the <see cref="Transform" /></summary>
            /// <returns>Returns the <see cref="Array" /> of children</returns>
            public Transform[] GetChildren()
            {
                Transform[] children = new Transform[transform.childCount];

                for (int i = 0; i < transform.childCount; i++)
                    children[i] = transform.GetChild(i);

                return children;
            }
        }

        extension(FsmVariables fsmVariables)
        {
            /// <summary>Adds a <see cref="NamedVariable" /> to the fsm's internal lookup array</summary>
            /// <param name="v">The variable to add</param>
            public void AddVariableLookup(NamedVariable v)
            {
                MethodInfo addVariableLookup = AccessTools.Method(typeof(FsmVariables), "AddVariableLookup");

                addVariableLookup.Invoke(fsmVariables, [v]);
            }

            /// <summary>Adds an array of <see cref="NamedVariable" /> s to the fsm's internal lookup array</summary>
            /// <param name="v">The variable to add</param>
            public void AddVariableLookup(NamedVariable[] vArray)
            {
                MethodInfo addVariableLookup = AccessTools.Method(typeof(FsmVariables), "AddVariableLookup");

                foreach (NamedVariable v in vArray)
                    addVariableLookup.Invoke(fsmVariables, [v]);
            }
        }
    }
}

// Added to allow for Init and Required keywords
namespace System.Runtime.CompilerServices
{
    /// <summary>
    /// Reserved to be used by the compiler for tracking metadata. This class should not be used by developers in source code.
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
#if SYSTEM_PRIVATE_CORELIB
    public
#else
    internal
#endif
    static class IsExternalInit
    {
    }

    [AttributeUsage(AttributeTargets.All, AllowMultiple = true, Inherited = false)]
    public sealed class CompilerFeatureRequiredAttribute : Attribute
    {
        /// <summary>
        /// Indicates that compiler support for a particular feature is required for the location where this attribute
        /// is applied.
        /// </summary>
        public CompilerFeatureRequiredAttribute(string featureName)
        {
            FeatureName = featureName;
        }

        /// <summary>The name of the compiler feature.</summary>
        public string FeatureName { get; }

        /// <summary>
        /// If true, the compiler can choose to allow access to the location where this attribute is applied if it does
        /// not understand <see cref="FeatureName" />.
        /// </summary>
        public bool IsOptional { get; init; }

        /// <summary>The <see cref="FeatureName" /> used for the ref structs C# feature.</summary>
        public const string RefStructs = nameof(RefStructs);

        /// <summary>The <see cref="FeatureName" /> used for the required members C# feature.</summary>
        public const string RequiredMembers = nameof(RequiredMembers);
    }

    /// <summary>Specifies that a type has required members or that a member is required.</summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
#if SYSTEM_PRIVATE_CORELIB
    public
#else
    internal
#endif
        sealed class RequiredMemberAttribute : Attribute
    {
    }
}

namespace System.Diagnostics.CodeAnalysis
{
    /// <summary>
    /// Specifies that this constructor sets all required members for the current type, and callers do not need to set
    /// any required members themselves.
    /// </summary>
    [AttributeUsage(AttributeTargets.Constructor, AllowMultiple = false, Inherited = false)]
#if SYSTEM_PRIVATE_CORELIB
    public
#else
    internal
#endif
        sealed class SetsRequiredMembersAttribute : Attribute
    { }
}