using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.SharePoint.Linq.Provider;

internal class SPServerDataContentType : SPDataContentType
{
	private SPContentType contentType;

	private SPDataContentType parent;

	private IEnumerable<SPDataField> fields;

	private string id;

	public override SPDataContentType Parent
	{
		get
		{
			if (parent == null)
			{
				parent = new SPServerDataContentType(contentType.Parent);
			}
			return parent;
		}
	}

	public override IEnumerable<SPDataField> Fields
	{
		get
		{
			if (fields == null)
			{
				fields = ((IEnumerable)contentType.Fields).AsEnumerable<SPField>().Select((Func<SPField, SPDataField>)((SPField f) => new SPServerDataField(f))).ToArray();
			}
			return fields;
		}
	}

	public override string Id
	{
		get
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			if (id == null)
			{
				id = ((object)contentType.Id/*cast due to .constrained prefix*/).ToString();
			}
			return id;
		}
	}

	public override string Name => contentType.Name;

	public override bool Hidden => contentType.Hidden;

	public override string Description => contentType.Description;

	public SPServerDataContentType(SPContentType contentType)
	{
		this.contentType = contentType;
	}
}
