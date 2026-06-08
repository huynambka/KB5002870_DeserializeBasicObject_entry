using System;
using System.Collections;
using System.Diagnostics;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002191 RID: 8593
	internal static class Verify
	{
		// Token: 0x060151DC RID: 86492 RVA: 0x00822BA0 File Offset: 0x00820DA0
		[DebuggerHidden]
		private static void DoFailTag(uint tag, ULSCat category, Type type, string format, params object[] args)
		{
			string text = ((args == null) ? format : string.Format(CultureInfo.CurrentCulture, format, args));
			if (!(null != type))
			{
				return;
			}
			if (type.IsSubclassOf(typeof(Exception)))
			{
				Exception ex = (Exception)Activator.CreateInstance(type, new object[] { text });
				throw SPUserCodeTracing.TraceExceptionTag(tag, category, ex, null, new object[0]);
			}
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Verify.ErrorMustSpecifyExceptionType, new object[] { type.ToString() }));
		}

		// Token: 0x060151DD RID: 86493 RVA: 0x00822C2B File Offset: 0x00820E2B
		[DebuggerHidden]
		private static void DoTestTag(uint tag, ULSCat category, bool expression, Type type, string format, params object[] args)
		{
			if (!expression)
			{
				Verify.DoFailTag(tag, category, type, format, args);
			}
		}

		// Token: 0x060151DE RID: 86494 RVA: 0x00822C3C File Offset: 0x00820E3C
		[DebuggerHidden]
		public static void FailTag(uint tag, ULSCat category, Type type, string format, params object[] args)
		{
			Verify.DoFailTag(tag, category, type, format, args);
		}

		// Token: 0x060151DF RID: 86495 RVA: 0x00822C49 File Offset: 0x00820E49
		[DebuggerHidden]
		public static void NotEmptyTag(uint tag, ULSCat category, string obj, Type type, string format, params object[] args)
		{
			Verify.DoTestTag(tag, category, !string.IsNullOrEmpty(obj), type, format, args);
		}

		// Token: 0x060151E0 RID: 86496 RVA: 0x00822C60 File Offset: 0x00820E60
		[DebuggerHidden]
		public static void NotEmptyTag(uint tag, ULSCat category, string obj, string format, params object[] args)
		{
			Verify.NotEmptyTag(tag, category, obj, typeof(InvalidOperationException), format, args);
		}

		// Token: 0x060151E1 RID: 86497 RVA: 0x00822C77 File Offset: 0x00820E77
		[DebuggerHidden]
		public static void NotEmptyTag(uint tag, ULSCat category, Guid obj, Type type, string format, params object[] args)
		{
			Verify.DoTestTag(tag, category, Guid.Empty != obj, type, format, args);
		}

		// Token: 0x060151E2 RID: 86498 RVA: 0x00822C90 File Offset: 0x00820E90
		[DebuggerHidden]
		public static void NotEmptyTag(uint tag, ULSCat category, Guid obj, string format, params object[] args)
		{
			Verify.NotEmptyTag(tag, category, obj, typeof(InvalidOperationException), format, args);
		}

		// Token: 0x060151E3 RID: 86499 RVA: 0x00822CA7 File Offset: 0x00820EA7
		[DebuggerHidden]
		public static void NotEmptyTag(uint tag, ULSCat category, ICollection obj, Type type, string format, params object[] args)
		{
			Verify.DoTestTag(tag, category, obj != null && obj.Count > 0, type, format, args);
		}

		// Token: 0x060151E4 RID: 86500 RVA: 0x00822CC4 File Offset: 0x00820EC4
		[DebuggerHidden]
		public static void NotEmptyTag(uint tag, ULSCat category, ICollection obj, string format, params object[] args)
		{
			Verify.NotEmptyTag(tag, category, obj, typeof(InvalidOperationException), format, args);
		}

		// Token: 0x060151E5 RID: 86501 RVA: 0x00822CDB File Offset: 0x00820EDB
		[DebuggerHidden]
		public static void NotNullTag(uint tag, ULSCat category, object obj, Type type, string format, params object[] args)
		{
			Verify.DoTestTag(tag, category, null != obj, type, format, args);
		}

		// Token: 0x060151E6 RID: 86502 RVA: 0x00822CF0 File Offset: 0x00820EF0
		[DebuggerHidden]
		public static void NotNullTag(uint tag, ULSCat category, object obj, string format, params object[] args)
		{
			Verify.NotNullTag(tag, category, obj, typeof(InvalidOperationException), format, args);
		}

		// Token: 0x060151E7 RID: 86503 RVA: 0x00822D07 File Offset: 0x00820F07
		[DebuggerHidden]
		public static void AreEqualTag<T>(uint tag, ULSCat category, T p1, T p2, Type type, string format, params object[] args)
		{
			Verify.DoTestTag(tag, category, p1 != null && p1.Equals(p2), type, format, args);
		}

		// Token: 0x060151E8 RID: 86504 RVA: 0x00822D34 File Offset: 0x00820F34
		[DebuggerHidden]
		public static void AreEqualTag<T>(uint tag, ULSCat category, T p1, T p2, string format, params object[] args)
		{
			Verify.AreEqualTag<T>(tag, category, p1, p2, typeof(InvalidOperationException), format, args);
		}

		// Token: 0x060151E9 RID: 86505 RVA: 0x00822D4D File Offset: 0x00820F4D
		[DebuggerHidden]
		public static void IsTrueTag(uint tag, ULSCat category, bool expression, Type type, string format, params object[] args)
		{
			Verify.DoTestTag(tag, category, expression, type, format, args);
		}

		// Token: 0x060151EA RID: 86506 RVA: 0x00822D5C File Offset: 0x00820F5C
		[DebuggerHidden]
		public static void IsTrueTag(uint tag, ULSCat category, bool expression, string format, params object[] args)
		{
			Verify.IsTrueTag(tag, category, expression, typeof(InvalidOperationException), format, args);
		}

		// Token: 0x060151EB RID: 86507 RVA: 0x00822D73 File Offset: 0x00820F73
		[DebuggerHidden]
		public static void IsFalseTag(uint tag, ULSCat category, bool expression, Type type, string format, params object[] args)
		{
			Verify.IsTrueTag(tag, category, !expression, type, format, args);
		}

		// Token: 0x060151EC RID: 86508 RVA: 0x00822D85 File Offset: 0x00820F85
		[DebuggerHidden]
		public static void IsFalseTag(uint tag, ULSCat category, bool expression, string format, params object[] args)
		{
			Verify.IsTrueTag(tag, category, !expression, typeof(InvalidOperationException), format, args);
		}

		// Token: 0x060151ED RID: 86509 RVA: 0x00822D9F File Offset: 0x00820F9F
		[DebuggerHidden]
		public static void IsTypeTag(uint tag, ULSCat category, Type type, object instance, Type exceptionType, string format, params object[] args)
		{
			Verify.DoTestTag(tag, category, null != type && type.IsInstanceOfType(instance), exceptionType, format, args);
		}

		// Token: 0x060151EE RID: 86510 RVA: 0x00822DC1 File Offset: 0x00820FC1
		[DebuggerHidden]
		public static void IsTypeTag(uint tag, ULSCat category, Type type, object instance, string format, params object[] args)
		{
			Verify.IsTypeTag(tag, category, type, instance, typeof(InvalidOperationException), format, args);
		}

		// Token: 0x060151EF RID: 86511 RVA: 0x00822DDC File Offset: 0x00820FDC
		[DebuggerHidden]
		public static void IsValidEnumTypeTag<TType>(string fieldName, TType value, uint tag, ULSCat category)
		{
			Verify.DoTestTag(tag, category, EnumUtilities.IsValidEnumType<TType>(value), typeof(ArgumentOutOfRangeException), Verify.ErrorEnumTypeValueOutOfRange, new object[] { value, fieldName });
		}

		// Token: 0x060151F0 RID: 86512 RVA: 0x00822E1C File Offset: 0x0082101C
		[DebuggerHidden]
		public static void IsWithinRangeTag<T>(uint tag, ULSCat category, T value, T minValue, T maxValue) where T : IComparable
		{
			Verify.DoTestTag(tag, category, value != null && value.CompareTo(minValue) >= 0 && value.CompareTo(maxValue) <= 0, typeof(ArgumentOutOfRangeException), Verify.ErrorArgumentOutOfRange, new object[] { value, "value", minValue, maxValue });
		}

		// Token: 0x060151F1 RID: 86513 RVA: 0x00822EA8 File Offset: 0x008210A8
		[DebuggerHidden]
		public static void ArgumentNotNullTag(uint tag, ULSCat category, object parameterValue, string parameterName)
		{
			Verify.NotNullTag(tag, category, parameterValue, typeof(ArgumentNullException), Verify.ErrorArgumentIsNullOrEmpty, new object[] { parameterName, parameterValue });
		}

		// Token: 0x060151F2 RID: 86514 RVA: 0x00822EDC File Offset: 0x008210DC
		[DebuggerHidden]
		public static void ArgumentNotEmptyTag(uint tag, ULSCat category, string parameterValue, string parameterName)
		{
			Verify.DoTestTag(tag, category, !string.IsNullOrEmpty(parameterValue), typeof(ArgumentNullException), Verify.ErrorArgumentIsNullOrEmpty, new object[] { parameterName, parameterValue });
		}

		// Token: 0x060151F3 RID: 86515 RVA: 0x00822F18 File Offset: 0x00821118
		[DebuggerHidden]
		public static void ArgumentNotEmptyTag(uint tag, ULSCat category, Array parameterValue, string parameterName)
		{
			Verify.DoTestTag(tag, category, parameterValue != null && 0 < parameterValue.Length, typeof(ArgumentNullException), Verify.ErrorArgumentIsNullOrEmpty, new object[] { parameterName, parameterValue });
		}

		// Token: 0x060151F4 RID: 86516 RVA: 0x00822F5C File Offset: 0x0082115C
		[DebuggerHidden]
		public static void ArgumentNotEmptyTag(uint tag, ULSCat category, Guid parameterValue, string parameterName)
		{
			Verify.DoTestTag(tag, category, parameterValue != Guid.Empty, typeof(ArgumentNullException), Verify.ErrorArgumentIsNullOrEmpty, new object[] { parameterName, parameterValue });
		}

		// Token: 0x060151F5 RID: 86517 RVA: 0x00822FA0 File Offset: 0x008211A0
		[DebuggerHidden]
		public static void ArgumentWithinRangeTag<T>(uint tag, ULSCat category, T parameterValue, string parameterName, T minValue, T maxValue) where T : IComparable
		{
			Verify.DoTestTag(tag, category, parameterValue != null && parameterValue.CompareTo(minValue) >= 0 && parameterValue.CompareTo(maxValue) <= 0, typeof(ArgumentOutOfRangeException), Verify.ErrorArgumentOutOfRange, new object[] { parameterValue, parameterName, minValue, maxValue });
		}

		// Token: 0x0400DBE4 RID: 56292
		private static string ErrorEnumTypeValueOutOfRange = "Specified value '{0}' for '{1}' does not exist in the enumeration.";

		// Token: 0x0400DBE5 RID: 56293
		private static string ErrorArgumentIsNullOrEmpty = "Specified value for '{0}' is invalid ('{1}')";

		// Token: 0x0400DBE6 RID: 56294
		private static string ErrorArgumentOutOfRange = "Specified value '{0}' for '{1}' lies outside of expected range [{2},{3}]";

		// Token: 0x0400DBE7 RID: 56295
		private static string ErrorMustSpecifyExceptionType = "Must specify an exception type! Your type is: {0}";
	}
}
