using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;
using Cobalt.SerializationElements.Filter;
using Cobalt.SerializationElements.FilterCustom;

namespace Cobalt;

[AutoRandomUsingConstructor]
public class FilterCustom : Filter, IEquatable<FilterCustom>
{
	public readonly ArrayGuid CustomFilterId;

	public readonly Atom CustomFilterData;

	public static readonly ArrayGuid GenericFdaTopologyFilter = new ArrayGuid("3795C2F6-70C2-46ec-8505-E4CBD2F6C79D");

	public static readonly ArrayGuid RootCellAndFirstChildCellFilter = new ArrayGuid("456B141C-B4D3-45DE-A136-928FDB4C338E");

	public static readonly ArrayGuid RootCellFilter = new ArrayGuid("5CDBEF84-567A-4742-AE5B-DA2FA51F6F45");

	public static readonly ArrayGuid BadOneNoteCustomRevisionRefactoringFilter = new ArrayGuid("C6A4f2C4-EFE0-42B8-86AB-8f78AE2A3751");

	private static readonly IdNamespace IdNamespace = new IdNamespace { 
	{
		typeof(ArgumentsElement),
		1
	} };

	public override IEnumerable<Filter> Children => Enumerable.Empty<Filter>();

	[AutoRandomConstructor]
	public FilterCustom(ArrayGuid customFilterId, Atom customFilterData, UnsupportedBehavior unsupportedBehavior = UnsupportedBehavior.Fail)
		: base(unsupportedBehavior)
	{
		CustomFilterId = customFilterId;
		CustomFilterData = customFilterData ?? Atom.Empty;
	}

	public override string ToString()
	{
		string text = ((CustomFilterId == GenericFdaTopologyFilter) ? "GenericFdaTopologyFilter" : ((CustomFilterId == RootCellAndFirstChildCellFilter) ? "RootCellAndFirstChildCellFilter" : ((CustomFilterId == RootCellFilter) ? "RootCellFilter" : ((!(CustomFilterId == BadOneNoteCustomRevisionRefactoringFilter)) ? CustomFilterId.ToString() : "BadOneNoteCustomRevisionRefactoringFilter"))));
		return string.Format(CultureInfo.InvariantCulture, "CustomFilter Type:{0}", new object[1] { text });
	}

	public override bool Equals(object right)
	{
		if (right == null)
		{
			return false;
		}
		if (GetType() != right.GetType())
		{
			return false;
		}
		if (object.ReferenceEquals(this, right))
		{
			return true;
		}
		return Equals((FilterCustom)right);
	}

	public bool Equals(FilterCustom other)
	{
		if (other == null)
		{
			return false;
		}
		if (GetType() != other.GetType())
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		if (CustomFilterId.Equals(other.CustomFilterId))
		{
			if (!object.ReferenceEquals(CustomFilterData, other.CustomFilterData))
			{
				if (CustomFilterData != null)
				{
					return CustomFilterData.Equals(other.CustomFilterData);
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public FilterCustom(RootElement rootElement)
		: base(rootElement)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			ArgumentsElement argumentsElement = rootElement.FindChild<ArgumentsElement>();
			CustomFilterId = argumentsElement.CustomFilterId;
			CustomFilterData = argumentsElement.CustomFilterData ?? Atom.Empty;
		}
	}

	protected override void OnSerializeDerived(SerializationWriter writer)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			writer.Write(new ArgumentsElement
			{
				CustomFilterId = CustomFilterId,
				CustomFilterData = CustomFilterData
			});
		}
	}
}
