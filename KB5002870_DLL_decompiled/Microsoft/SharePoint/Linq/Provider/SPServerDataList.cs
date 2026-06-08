using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.SharePoint.Linq.Provider;

internal class SPServerDataList : SPDataList
{
	private IEnumerable<SPDataField> fields;

	private IEnumerable<SPDataContentType> contentTypes;

	private string name;

	public SPList List { get; private set; }

	public override IEnumerable<SPDataField> Fields
	{
		get
		{
			if (fields == null)
			{
				fields = ((IEnumerable)List.Fields).AsEnumerable<SPField>().Select((Func<SPField, SPDataField>)((SPField f) => new SPServerDataField(f))).ToArray();
			}
			return fields;
		}
	}

	public override bool Hidden => List.Hidden;

	public override bool IsVirtual => null != List.DataSource;

	public override bool EnableAttachments => List.EnableAttachments;

	public override string Description => List.Description;

	public override Guid Id => List.ID;

	public override bool IsUserInfoList => 112 == (int)List.BaseTemplate;

	public override string ServerRelativeUrl => List.RootFolder.ServerRelativeUrl;

	public override IEnumerable<SPDataContentType> ContentTypes
	{
		get
		{
			if (contentTypes == null)
			{
				contentTypes = ((IEnumerable)List.ContentTypes).AsEnumerable<SPContentType>().Select((Func<SPContentType, SPDataContentType>)((SPContentType c) => new SPServerDataContentType(c))).ToArray();
			}
			return contentTypes;
		}
	}

	public override string Name => name;

	public override SPDataBaseType BaseType
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected I4, but got Unknown
			SPBaseType baseType = List.BaseType;
			return (baseType - -1) switch
			{
				4 => SPDataBaseType.DiscussionBoard, 
				2 => SPDataBaseType.DocumentLibrary, 
				1 => SPDataBaseType.GenericList, 
				6 => SPDataBaseType.Issue, 
				5 => SPDataBaseType.Survey, 
				3 => SPDataBaseType.Unused, 
				_ => SPDataBaseType.UnspecifiedBaseType, 
			};
		}
	}

	public SPServerDataList(SPList list)
		: this(list, list.Title)
	{
	}

	public SPServerDataList(SPList list, string name)
	{
		List = list;
		this.name = name;
	}
}
