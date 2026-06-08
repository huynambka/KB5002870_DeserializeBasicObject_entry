using System;
using System.Data;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class HyperlinkValidator
{
	private IPlatformContext _context;

	private static string _protocol = "://";

	private static string _subaddress = "#";

	public HyperlinkValidator(IPlatformContext context)
	{
		_context = context;
	}

	public void ValidateAndPopulate(DataRow row, DataColumn friendlyName, DataColumn address, DataColumn subAddress)
	{
		if (row == null)
		{
			throw new ArgumentNullException("row");
		}
		if (HasValue(row, address))
		{
			string text = (string)row[address];
			if (text != null && text.Length > 255)
			{
				_context.Error.AddRowErrorTag(942815096u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, PSErrorID.ResourceHyperlinkInvalid);
				return;
			}
			if (!HasValue(row, friendlyName))
			{
				row[friendlyName] = GetFriendlyName(text);
			}
			if (HasSubAddress(text))
			{
				row[subAddress] = GetSubAddress(text);
				row[address] = GetAddress(text);
			}
		}
		else if (HasValue(row, friendlyName))
		{
			string text2 = (string)row[friendlyName];
			if (text2 != null && text2.Length > 255)
			{
				_context.Error.AddRowErrorTag(942815097u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, PSErrorID.ResourceHyperlinkInvalid);
				return;
			}
			if (!HasValue(row, address))
			{
				if (HasSubAddress(text2))
				{
					row[subAddress] = GetSubAddress(text2);
				}
				row[address] = GetAddress(text2);
				row[friendlyName] = GetFriendlyName(text2);
			}
		}
		else if (HasValue(row, subAddress))
		{
			string text3 = (string)row[subAddress];
			if (text3 != null && text3.Length > 255)
			{
				_context.Error.AddRowErrorTag(942815098u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, PSErrorID.ResourceHyperlinkInvalid);
				return;
			}
			if (!HasValue(row, address))
			{
				if (HasSubAddress(text3))
				{
					row[subAddress] = GetSubAddress(text3);
					row[address] = GetAddress(text3);
					if (!HasValue(row, friendlyName))
					{
						row[friendlyName] = GetFriendlyName(text3);
					}
				}
				else
				{
					row[friendlyName] = text3;
				}
			}
		}
		if (!HasValue(row, address))
		{
			return;
		}
		try
		{
			Uri baseUri = new Uri((string)row[address]);
			if (HasValue(row, subAddress))
			{
				new Uri(baseUri, (string)row[subAddress]);
			}
		}
		catch (UriFormatException)
		{
			_context.Error.AddRowErrorTag(942815329u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, PSErrorID.ResourceHyperlinkInvalid);
		}
	}

	private static bool HasSubAddress(string s)
	{
		return s.Contains(_subaddress);
	}

	private static string GetFriendlyName(string s)
	{
		int num = s.IndexOf(_protocol, StringComparison.CurrentCulture);
		int num2 = s.IndexOf(_subaddress, StringComparison.CurrentCulture);
		if (num > 0)
		{
			if (num2 > 0)
			{
				return s.Substring(num + _protocol.Length, num2 - (num + _protocol.Length));
			}
			return s.Substring(num + _protocol.Length);
		}
		if (num2 > 0)
		{
			return s.Substring(0, num2);
		}
		return s;
	}

	private static string GetSubAddress(string s)
	{
		return s.Substring(s.IndexOf(_subaddress, StringComparison.CurrentCulture) + 1);
	}

	private static string GetAddress(string s)
	{
		int num = s.IndexOf(_subaddress, StringComparison.CurrentCulture);
		if (num <= 0)
		{
			return s;
		}
		return s.Substring(0, num);
	}

	private static bool HasValue(DataRow row, DataColumn dc)
	{
		if (row.IsNull(dc))
		{
			return false;
		}
		return ((string)row[dc]).Length > 0;
	}
}
