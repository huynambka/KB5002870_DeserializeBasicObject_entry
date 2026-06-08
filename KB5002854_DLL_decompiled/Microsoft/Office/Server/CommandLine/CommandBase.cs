using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint.StsAdmin;

namespace Microsoft.Office.Server.CommandLine;

internal abstract class CommandBase : ISPStsadmCommand
{
	private ParameterCollection m_Parameters;

	private List<string> m_MissingParameters = new List<string>();

	private List<string> m_UnknownParameters = new List<string>();

	protected Result m_Outcome;

	protected StringBuilder m_OutputBuilder = new StringBuilder();

	public ParameterCollection Parameters => m_Parameters;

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

	public abstract string HelpMessage { get; }

	public CommandBase()
	{
		m_Parameters = new ParameterCollection();
	}

	public void Initialize(StringDictionary arguments)
	{
		MakeDefaultParameters();
		SetParameterValues(arguments);
		foreach (Parameter value in Parameters.Values)
		{
			if (value.IsMissing)
			{
				m_MissingParameters.Add(value.Name);
			}
		}
	}

	public virtual void ValidateSyntax()
	{
		checked
		{
			if (RequiredParametersMissing)
			{
				m_Outcome = Result.InvalidSyntax;
				StringBuilder stringBuilder = new StringBuilder();
				foreach (string missingParameter in m_MissingParameters)
				{
					stringBuilder.Append(missingParameter);
					stringBuilder.Append(", ");
				}
				if (stringBuilder.ToString().EndsWith(", ", StringComparison.OrdinalIgnoreCase))
				{
					stringBuilder.Length -= 2;
				}
				m_OutputBuilder.Append(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString("RequiredArgumentsMissingErrorText"), new object[1] { stringBuilder.ToString() }));
				m_OutputBuilder.Append(Environment.NewLine);
			}
			if (!UnknownParametersPresent)
			{
				return;
			}
			m_Outcome = Result.InvalidSyntax;
			StringBuilder stringBuilder2 = new StringBuilder();
			foreach (string unknownParameter in m_UnknownParameters)
			{
				stringBuilder2.Append(unknownParameter);
				stringBuilder2.Append(", ");
			}
			if (stringBuilder2.ToString().EndsWith(", ", StringComparison.OrdinalIgnoreCase))
			{
				stringBuilder2.Length -= 2;
			}
			m_OutputBuilder.Append(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString("InvalidArgumentsgErrorText"), new object[1] { stringBuilder2.ToString() }));
			m_OutputBuilder.Append(Environment.NewLine);
		}
	}

	public virtual void ValidateInput()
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
					stringBuilder.Append("\n");
				}
			}
		}
		if (!flag)
		{
			m_OutputBuilder.Append(stringBuilder.ToString());
		}
	}

	public abstract void MakeDefaultParameters();

	public void SetParameterValues(StringDictionary arguments)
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

	public virtual int GetParameterPosition(string argument)
	{
		return 0;
	}

	public abstract void Execute();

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
		ULS.ShipAssertTag(896757091u, ULSCat.msoulscat_commandbase_cs, m_Outcome != Result.None);
		int num = 0;
		if (m_Outcome == Result.InvalidSyntax)
		{
			num = -2;
		}
		else if (m_Outcome == Result.InvalidInput || m_Outcome == Result.Error)
		{
			num = -1;
		}
		if (num < 0 && m_OutputBuilder.Length == 0)
		{
			output = StringResourceManager.GetString("CommandLine_GenericFailure");
		}
		else
		{
			output = m_OutputBuilder.ToString();
		}
		return num;
	}

	public string GetHelpMessage(string command)
	{
		return HelpMessage;
	}
}
