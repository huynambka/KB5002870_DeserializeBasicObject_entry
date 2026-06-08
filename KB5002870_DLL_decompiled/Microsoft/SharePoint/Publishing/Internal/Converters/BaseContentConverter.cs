using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Permissions;

namespace Microsoft.SharePoint.Publishing.Internal.Converters;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public abstract class BaseContentConverter
{
	private enum FileStatus
	{
		New,
		Existing,
		NewOrExisting
	}

	private enum Tokens
	{
		ConfigFileSwitch,
		ConfigFileData,
		InputFileSwitch,
		InputFileData,
		LogFileSwitch,
		LogFileData,
		OutputFileSwitch,
		OutputFileData,
		ShowSyntax,
		Unknown
	}

	private const string InputFileParameter = "in";

	private const string LogFileParameter = "log";

	private const string OutputFileParameter = "out";

	private const string ConfigFileParameter = "config";

	private const string HelpParameter = "help";

	private const string HelpParameterAlternate = "?";

	private static readonly char[] ParameterPrefixes = new char[2] { '-', '/' };

	private string inputFilePath = "";

	private string logFilePath = "";

	private string outputFilePath = "";

	private string configFilePath = "";

	private bool showSyntax;

	protected string InputFilePath => inputFilePath;

	protected string LogFilePath => logFilePath;

	protected string OutputFilePath => outputFilePath;

	protected string ConfigFilePath => configFilePath;

	protected bool ShowSyntax => showSyntax;

	private static void WriteSyntax(Assembly a)
	{
		Console.WriteLine(string.Format(CultureInfo.InvariantCulture, Resources.GetString("BaseConverterCommandLineSyntax"), new object[1] { a.GetName().Name }));
	}

	public void Execute(string[] args)
	{
		if (args == null || args.GetLength(0) == 0 || !ParseArgs(args))
		{
			Console.WriteLine(Resources.GetString("BaseConverterErrorUnknownParameters"));
			WriteSyntax(Assembly.GetCallingAssembly());
			return;
		}
		if (showSyntax)
		{
			WriteSyntax(Assembly.GetCallingAssembly());
			return;
		}
		string text = null;
		if (!string.IsNullOrEmpty(logFilePath))
		{
			text = verifyNewOrExistingFile(logFilePath, FileStatus.NewOrExisting);
			if (string.IsNullOrEmpty(text))
			{
				Console.WriteLine(Resources.GetString("BaseConverterErrorUnableToOpenOrCreateLogFile"));
				return;
			}
			logFilePath = text;
		}
		if (!string.IsNullOrEmpty(configFilePath))
		{
			text = verifyNewOrExistingFile(configFilePath, FileStatus.Existing);
			if (string.IsNullOrEmpty(text))
			{
				Console.WriteLine(Resources.GetString("BaseConverterErrorUnableToOpenConfigFile"));
				return;
			}
			configFilePath = text;
		}
		text = verifyNewOrExistingFile(inputFilePath, FileStatus.Existing);
		if (string.IsNullOrEmpty(text))
		{
			Console.WriteLine(Resources.GetString("BaseConverterErrorUnableToOpenInputFile"));
			return;
		}
		inputFilePath = text;
		text = verifyNewOrExistingFile(outputFilePath, FileStatus.NewOrExisting);
		if (string.IsNullOrEmpty(text))
		{
			Console.WriteLine(Resources.GetString("BaseConverterErrorUnableToCreateOutputFile"));
			return;
		}
		outputFilePath = text;
		try
		{
			Convert();
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.Message);
			throw;
		}
	}

	private string verifyNewOrExistingFile(string filePath, FileStatus fileStatus)
	{
		string result = null;
		if (!string.IsNullOrEmpty(filePath))
		{
			FileInfo fileInfo = new FileInfo(filePath);
			if (fileInfo != null)
			{
				if (fileInfo.Exists)
				{
					if (fileStatus != FileStatus.New)
					{
						try
						{
							StreamReader streamReader = null;
							streamReader = fileInfo.OpenText();
							streamReader.Close();
							result = fileInfo.FullName;
						}
						catch (FileNotFoundException)
						{
							return null;
						}
					}
				}
				else if (fileStatus != FileStatus.Existing)
				{
					StreamWriter streamWriter = null;
					streamWriter = fileInfo.CreateText();
					streamWriter.Close();
					result = fileInfo.FullName;
				}
			}
		}
		return result;
	}

	protected bool ParseArgs(string[] args)
	{
		Tokens tokens = Tokens.Unknown;
		foreach (string text in args)
		{
			Tokens tokens2 = Tokens.Unknown;
			object obj = null;
			if (!string.IsNullOrEmpty(text) && (text[0] == ParameterPrefixes[0] || text[0] == ParameterPrefixes[1]))
			{
				switch (text.TrimStart(ParameterPrefixes).ToLower(CultureInfo.InvariantCulture))
				{
				case "in":
					if (tokens != Tokens.Unknown)
					{
						Console.WriteLine(Resources.GetString("BaseConverterErrorUnexpectedParameterSequence"));
						return false;
					}
					tokens2 = Tokens.InputFileSwitch;
					break;
				case "help":
				case "?":
					if (tokens != Tokens.Unknown)
					{
						Console.WriteLine(Resources.GetString("BaseConverterErrorUnexpectedParameterSequence"));
						return false;
					}
					tokens2 = Tokens.ShowSyntax;
					break;
				case "log":
					if (tokens != Tokens.Unknown)
					{
						Console.WriteLine(Resources.GetString("BaseConverterErrorUnexpectedParameterSequence"));
						return false;
					}
					tokens2 = Tokens.LogFileSwitch;
					break;
				case "out":
					if (tokens != Tokens.Unknown)
					{
						Console.WriteLine(Resources.GetString("BaseConverterErrorUnexpectedParameterSequence"));
						return false;
					}
					tokens2 = Tokens.OutputFileSwitch;
					break;
				case "config":
					if (tokens != Tokens.Unknown)
					{
						Console.WriteLine(Resources.GetString("BaseConverterErrorUnexpectedParameterSequence"));
						return false;
					}
					tokens2 = Tokens.ConfigFileSwitch;
					break;
				}
			}
			if (tokens2 == Tokens.Unknown)
			{
				switch (tokens)
				{
				case Tokens.InputFileData:
				{
					FileInfo fileInfo3;
					try
					{
						fileInfo3 = new FileInfo(text);
					}
					catch (FileNotFoundException)
					{
						Console.WriteLine(Resources.GetString("BaseConverterErrorInvalidInputFilePath"));
						return false;
					}
					if (fileInfo3 == null)
					{
						Console.WriteLine(Resources.GetString("BaseConverterErrorInvalidInputFilePath"));
						return false;
					}
					if (fileInfo3 != null)
					{
						tokens2 = Tokens.InputFileData;
						obj = fileInfo3.FullName;
					}
					break;
				}
				case Tokens.LogFileData:
					if (!string.IsNullOrEmpty(text))
					{
						FileInfo fileInfo2;
						try
						{
							fileInfo2 = new FileInfo(text);
						}
						catch (FileNotFoundException)
						{
							Console.WriteLine(Resources.GetString("BaseConverterErrorInvalidLogFilePath"));
							return false;
						}
						if (fileInfo2 == null)
						{
							Console.WriteLine(Resources.GetString("BaseConverterErrorInvalidLogFilePath"));
							return false;
						}
						if (fileInfo2 != null)
						{
							tokens2 = Tokens.LogFileData;
							obj = fileInfo2.FullName;
						}
					}
					else
					{
						tokens2 = Tokens.LogFileData;
						obj = string.Empty;
					}
					break;
				case Tokens.OutputFileData:
				{
					FileInfo fileInfo4;
					try
					{
						fileInfo4 = new FileInfo(text);
					}
					catch (FileNotFoundException)
					{
						Console.WriteLine(Resources.GetString("BaseConverterErrorInvalidOutputFilePath"));
						return false;
					}
					if (fileInfo4 == null)
					{
						Console.WriteLine(Resources.GetString("BaseConverterErrorInvalidOutputFilePath"));
						return false;
					}
					if (fileInfo4 != null)
					{
						tokens2 = Tokens.OutputFileData;
						obj = fileInfo4.FullName;
					}
					break;
				}
				case Tokens.ConfigFileData:
					if (!string.IsNullOrEmpty(text))
					{
						FileInfo fileInfo;
						try
						{
							fileInfo = new FileInfo(text);
						}
						catch (FileNotFoundException)
						{
							Console.WriteLine(Resources.GetString("BaseConverterErrorInvalidConfigFilePath"));
							return false;
						}
						if (fileInfo == null)
						{
							Console.WriteLine(Resources.GetString("BaseConverterErrorInvalidConfigFilePath"));
							return false;
						}
						if (fileInfo != null)
						{
							tokens2 = Tokens.ConfigFileData;
							obj = fileInfo.FullName;
						}
					}
					else
					{
						tokens2 = Tokens.ConfigFileData;
						obj = string.Empty;
					}
					break;
				default:
					Console.WriteLine(Resources.GetString("BaseConverterErrorUnexpectedParameterSequence"));
					return false;
				}
			}
			switch (tokens2)
			{
			case Tokens.InputFileSwitch:
				tokens = Tokens.InputFileData;
				break;
			case Tokens.InputFileData:
				inputFilePath = obj as string;
				tokens = Tokens.Unknown;
				break;
			case Tokens.LogFileSwitch:
				tokens = Tokens.LogFileData;
				break;
			case Tokens.LogFileData:
				logFilePath = obj as string;
				tokens = Tokens.Unknown;
				break;
			case Tokens.OutputFileSwitch:
				tokens = Tokens.OutputFileData;
				break;
			case Tokens.OutputFileData:
				outputFilePath = obj as string;
				tokens = Tokens.Unknown;
				break;
			case Tokens.ConfigFileSwitch:
				tokens = Tokens.ConfigFileData;
				break;
			case Tokens.ConfigFileData:
				configFilePath = obj as string;
				tokens = Tokens.Unknown;
				break;
			case Tokens.ShowSyntax:
				showSyntax = true;
				tokens = Tokens.Unknown;
				break;
			default:
				Console.WriteLine(Resources.GetString("BaseConverterErrorUnknownParameter") + ": arg");
				return false;
			}
		}
		return tokens == Tokens.Unknown;
	}

	protected abstract void Convert();
}
