using System;
using Microsoft.Office.Word.Server.Service;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Word.Server.Powershell;

internal sealed class WordServiceApplicationPipeBind : SPCmdletPipeBind<WordServiceApplication>
{
	private Guid m_Id;

	private string m_Name;

	public WordServiceApplicationPipeBind(WordServiceApplication app)
	{
		m_Id = ((SPPersistedObject)app).Id;
	}

	public WordServiceApplicationPipeBind(Guid guid)
	{
		m_Id = guid;
	}

	public WordServiceApplicationPipeBind(string name)
	{
		if (!string.IsNullOrEmpty(name))
		{
			try
			{
				m_Id = new Guid(name);
			}
			catch (FormatException)
			{
			}
			catch (OverflowException)
			{
			}
			if (m_Id == Guid.Empty)
			{
				m_Name = name;
			}
		}
	}

	public override WordServiceApplication Read()
	{
		WordService wordService = WordService.FindService(SPFarm.Local, throwIfNotFound: true);
		WordServiceApplication result = null;
		string errorString = null;
		if (m_Id != Guid.Empty)
		{
			result = wordService.FindApplicationCore(m_Id, out errorString);
		}
		else if (!string.IsNullOrEmpty(m_Name))
		{
			result = wordService.FindApplicationCore(m_Name, out errorString);
		}
		if (!string.IsNullOrEmpty(errorString))
		{
			throw new InvalidOperationException(errorString);
		}
		return result;
	}

	protected override void Discover(WordServiceApplication instance)
	{
	}
}
