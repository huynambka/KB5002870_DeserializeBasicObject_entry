using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search;
using Microsoft.SharePoint.StsAdmin;

namespace Microsoft.Search.Administration.CommandLine;

internal abstract class CommandBase : ISPStsadmCommand
{
	private ParameterCollection m_Parameters;

	private List<string> m_MissingParameters = new List<string>();

	private List<string> m_UnknownParameters = new List<string>();

	protected Result m_Outcome;

	protected StringBuilder m_OutputBuilder = new StringBuilder();

	internal ParameterCollection Parameters => m_Parameters;

	protected bool UnknownParametersPresent
	{
		get
		{
			if (m_UnknownParameters != null)
			{
				return m_UnknownParameters.Count > 0;
			}
			return false;
		}
	}

	protected bool RequiredParametersMissing
	{
		get
		{
			if (m_MissingParameters != null)
			{
				return m_MissingParameters.Count > 0;
			}
			return false;
		}
	}

	internal abstract string HelpMessage { get; }

	internal CommandBase()
	{
		m_Parameters = new ParameterCollection();
	}

	internal void Initialize(StringDictionary arguments)
	{
		MakeDefaultParameters();
		SetParameterValues(arguments);
		foreach (Parameter value in Parameters.Values)
		{
			value.Initialize();
			if (value.IsMissing)
			{
				m_MissingParameters.Add(value.Name);
			}
		}
	}

	internal virtual void ValidateSyntax()
	{
		if (RequiredParametersMissing)
		{
			m_Outcome = Result.InvalidSyntax;
			m_OutputBuilder.Append(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.RequiredArgumentsMissingErrorText), new object[1] { string.Join(", ", m_MissingParameters.ToArray()) }));
			m_OutputBuilder.Append(Environment.NewLine);
		}
		if (UnknownParametersPresent)
		{
			m_Outcome = Result.InvalidSyntax;
			m_OutputBuilder.Append(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.InvalidArgumentsgErrorText), new object[1] { string.Join(", ", m_UnknownParameters.ToArray()) }));
			m_OutputBuilder.Append(Environment.NewLine);
		}
	}

	internal virtual void ValidateInput()
	{
		bool flag = true;
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Parameter value in Parameters.Values)
		{
			if (value.IsSpecified)
			{
				string text = value.Validate();
				if (text != null)
				{
					flag = false;
					m_Outcome = Result.InvalidInput;
					stringBuilder.Append(text);
					stringBuilder.Append(Environment.NewLine);
				}
			}
		}
		if (!flag)
		{
			m_OutputBuilder.Append(stringBuilder.ToString());
		}
	}

	internal abstract void MakeDefaultParameters();

	internal void SetParameterValues(StringDictionary arguments)
	{
		foreach (string key in arguments.Keys)
		{
			if (key.Equals("o", StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			try
			{
				Parameter parameter = Parameters[key];
				int parameterPosition = GetParameterPosition(key);
				if (parameter == null)
				{
					m_UnknownParameters.Add(key);
				}
				else
				{
					parameter.SetValue(arguments[key], parameterPosition);
				}
			}
			catch (KeyNotFoundException)
			{
				m_UnknownParameters.Add(key);
			}
		}
	}

	internal virtual int GetParameterPosition(string argument)
	{
		return 0;
	}

	internal abstract void Execute();

	public int Run(string command, StringDictionary keyValues, out string output)
	{
		Initialize(keyValues);
		ValidateSyntax();
		if (m_Outcome == Result.None)
		{
			ValidateInput();
			if (m_Outcome == Result.None)
			{
				Execute();
			}
		}
		ULS.ShipAssertTag(1684812899u, ULSCat.msoulscat_SEARCH_Admin, m_Outcome != Result.None);
		int result = 0;
		if (m_Outcome == Result.InvalidSyntax)
		{
			result = -2;
		}
		else if (m_Outcome == Result.InvalidInput || m_Outcome == Result.Error)
		{
			result = -1;
		}
		output = m_OutputBuilder.ToString();
		return result;
	}

	public string GetHelpMessage(string command)
	{
		return HelpMessage;
	}

	protected bool Continue(string warningMessage, string stopMessage)
	{
		Console.Write(warningMessage);
		string text;
		do
		{
			text = Console.ReadLine().Trim();
			if (text.Equals("y", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		while (!text.Equals("n", StringComparison.OrdinalIgnoreCase));
		Console.WriteLine(stopMessage);
		return false;
	}
}
