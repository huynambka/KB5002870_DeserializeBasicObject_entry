using System.IO;
using Microsoft.Ceres.Evaluation.Operators.Expressions.FunctionPlugIn;

namespace Microsoft.Ceres.Evaluation.Operators.Expressions.BuiltIn;

public static class FileFunctions
{
	[FunctionInfo("Gets the name portion of a full file name.")]
	[Groups("Environment")]
	[Groups("String")]
	public static string FileName(string arg)
	{
		if (arg == null)
		{
			return null;
		}
		FileInfo fileInfo = new FileInfo(arg);
		return fileInfo.Name;
	}

	[FunctionInfo("Gets the name portion of a full file name, optionally without the extension.")]
	[Groups("Environment")]
	[Groups("String")]
	public static string FileName(string arg, bool? excludeExtension)
	{
		if (arg == null || !excludeExtension.HasValue)
		{
			return null;
		}
		if (!excludeExtension.Value)
		{
			return FileName(arg);
		}
		FileInfo fileInfo = new FileInfo(arg);
		string text = fileInfo.Name;
		string extension = fileInfo.Extension;
		if (!string.IsNullOrEmpty(extension))
		{
			text = text.Substring(0, text.Length - extension.Length);
		}
		return text;
	}

	[FunctionInfo("Gets the extension of a file.")]
	[Groups("Environment")]
	[Groups("String")]
	public static string Extension(string arg)
	{
		if (arg == null)
		{
			return null;
		}
		FileInfo fileInfo = new FileInfo(arg);
		return fileInfo.Extension;
	}
}
