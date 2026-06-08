using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm.Csdl.CsdlSemantics;

namespace Microsoft.OData.Edm.Csdl;

internal static class EdmEnumValueParser
{
	internal static bool TryParseEnumMember(string value, IEdmModel model, EdmLocation location, out IEnumerable<IEdmEnumMember> result)
	{
		result = null;
		if (value == null || model == null)
		{
			return false;
		}
		bool flag = false;
		string[] array = value.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
		if (!array.Any())
		{
			return false;
		}
		string text = array[0].Split('/').FirstOrDefault();
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		IEdmEnumType edmEnumType = model.FindType(text) as IEdmEnumType;
		if (edmEnumType == null)
		{
			edmEnumType = new UnresolvedEnumType(text, location);
			flag = true;
		}
		else if (array.Count() > 1 && (!edmEnumType.IsFlags || !IsEnumIntegerType(edmEnumType)))
		{
			return false;
		}
		List<IEdmEnumMember> list = new List<IEdmEnumMember>();
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			string[] path = text2.Split('/');
			if (path.Count() != 2)
			{
				return false;
			}
			if (path[0] != text)
			{
				return false;
			}
			if (!flag)
			{
				IEdmEnumMember edmEnumMember = edmEnumType.Members.SingleOrDefault((IEdmEnumMember m) => m.Name == path[1]);
				if (edmEnumMember == null)
				{
					return false;
				}
				list.Add(edmEnumMember);
			}
			else
			{
				list.Add(new UnresolvedEnumMember(path[1], edmEnumType, location));
			}
		}
		result = list;
		return true;
	}

	internal static bool IsEnumIntegerType(IEdmEnumType enumType)
	{
		if (enumType.UnderlyingType.PrimitiveKind != EdmPrimitiveTypeKind.Byte && enumType.UnderlyingType.PrimitiveKind != EdmPrimitiveTypeKind.SByte && enumType.UnderlyingType.PrimitiveKind != EdmPrimitiveTypeKind.Int16 && enumType.UnderlyingType.PrimitiveKind != EdmPrimitiveTypeKind.Int32)
		{
			return enumType.UnderlyingType.PrimitiveKind == EdmPrimitiveTypeKind.Int64;
		}
		return true;
	}
}
