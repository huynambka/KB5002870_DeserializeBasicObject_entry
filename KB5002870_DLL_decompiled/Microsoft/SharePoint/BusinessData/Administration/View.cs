using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class View
{
	public enum ViewComparisonResult
	{
		SubSet = -1,
		Equal,
		SuperSet,
		Incompatible
	}

	private FieldTypeDescriptorCollection fields;

	private MethodInstance methodInstance;

	public FieldTypeDescriptorCollection Fields => fields;

	public View(MethodInstance methodInstance)
	{
		if (methodInstance == null)
		{
			throw new ArgumentNullException("methodInstance");
		}
		this.methodInstance = methodInstance;
		fields = new FieldTypeDescriptorCollection(methodInstance.Name, methodInstance.Method.Entity, methodInstance.MetadataCatalog);
	}

	public string GetXmlSchema()
	{
		MethodInstance methodInstance = this.methodInstance;
		return methodInstance.MetadataCatalog.ServiceApplicationProxy.GetXmlSchemaForView((MethodInstanceStruct)methodInstance.CreateStruct());
	}

	public ViewComparisonResult CompareViews(View viewToCompare, bool ignoreReadOnly)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		if (viewToCompare == null)
		{
			throw new ArgumentNullException("viewToCompare");
		}
		IDictionary<string, bool> dictionary = new Dictionary<string, bool>();
		foreach (TypeDescriptor field in Fields)
		{
			dictionary.Add(field.Name, (short)(field.Flags & 0x10) == 16);
		}
		bool flag = false;
		foreach (TypeDescriptor field2 in viewToCompare.Fields)
		{
			if (dictionary.Remove(field2.Name))
			{
				continue;
			}
			if (ignoreReadOnly)
			{
				if ((short)(field2.Flags & 0x10) != 16)
				{
					flag = true;
				}
			}
			else
			{
				flag = true;
			}
		}
		int num;
		if (ignoreReadOnly)
		{
			num = 0;
			foreach (KeyValuePair<string, bool> item in dictionary)
			{
				if (!item.Value)
				{
					num++;
				}
			}
		}
		else
		{
			num = dictionary.Count;
		}
		if (flag)
		{
			if (num == 0)
			{
				return ViewComparisonResult.SubSet;
			}
			return ViewComparisonResult.Incompatible;
		}
		if (num == 0)
		{
			return ViewComparisonResult.Equal;
		}
		return ViewComparisonResult.SuperSet;
	}
}
