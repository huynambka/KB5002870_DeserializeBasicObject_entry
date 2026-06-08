using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPResourceBudgetExceededException : SPException
{
	private const string ResourceTallyTypeSerializationName = "TallyType";

	private const string ResourceKindSerializationName = "Kind";

	private const string LimitSerializationName = "Limit";

	private const string ValueSerializationName = "Value";

	private const string IsFarmWideSerializationName = "IsFarmWide";

	internal SPResourceTallyType TallyType { get; private set; }

	internal SPResourceKind Kind { get; private set; }

	internal int Limit { get; private set; }

	internal int Value { get; private set; }

	internal bool IsFarmWide { get; private set; }

	public override string Message
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return string.Format(CultureInfo.CurrentCulture, "ResourceBudgetExceeded", new object[3] { Kind, Limit, Value });
		}
	}

	internal SPResourceBudgetExceededException(SPResourceTallyType tallyType, SPResourceKind kind, int limit, int value, bool isFarmWide)
	{
		TallyType = tallyType;
		Kind = kind;
		Limit = limit;
		Value = value;
		IsFarmWide = isFarmWide;
	}

	private SPResourceBudgetExceededException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
		TallyType = (SPResourceTallyType)si.GetInt16("TallyType");
		Kind = (SPResourceKind)si.GetInt16("Kind");
		Limit = si.GetInt32("Limit");
		Value = si.GetInt32("Value");
		IsFarmWide = si.GetBoolean("IsFarmWide");
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void GetObjectData(SerializationInfo si, StreamingContext context)
	{
		base.GetObjectData(si, context);
		si.AddValue("TallyType", (short)TallyType);
		si.AddValue("Kind", (short)Kind);
		si.AddValue("Limit", Limit);
		si.AddValue("Value", Value);
		si.AddValue("IsFarmWide", IsFarmWide);
	}
}
