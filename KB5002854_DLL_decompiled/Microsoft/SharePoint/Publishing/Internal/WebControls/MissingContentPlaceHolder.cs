using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[Serializable]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class MissingContentPlaceHolder : FileMessage
{
	public List<string> ListOfMissingHolders { get; set; }

	public MissingContentPlaceHolder()
	{
	}

	internal MissingContentPlaceHolder(FileMessageType type, string tokenId, List<string> missingContentPlaceHolders)
		: base(type, tokenId)
	{
		ListOfMissingHolders = missingContentPlaceHolders;
	}

	internal override string GenerateMessage()
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		foreach (string listOfMissingHolder in ListOfMissingHolders)
		{
			if (!flag)
			{
				stringBuilder.Append(", ");
			}
			stringBuilder.Append(listOfMissingHolder);
			flag = false;
		}
		return string.Format(CultureInfo.CurrentCulture, base.GenerateMessage(), new object[1] { stringBuilder.ToString() });
	}
}
