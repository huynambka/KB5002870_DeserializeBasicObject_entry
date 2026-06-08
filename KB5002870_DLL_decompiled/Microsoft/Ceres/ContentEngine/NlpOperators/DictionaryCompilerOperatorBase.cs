using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Ceres.ContentEngine.NlpOperators.OperatorProperties;
using Microsoft.Ceres.ContentEngine.Operators;
using Microsoft.Ceres.ContentEngine.Operators.BuiltIn.Util;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;

namespace Microsoft.Ceres.ContentEngine.NlpOperators;

[Serializable]
public abstract class DictionaryCompilerOperatorBase<T> : AbstractCcrOperator<T>, IOperatorWithPrimaryInput where T : OperatorBase
{
	internal const string PartOfAssemblyVersionInvalid = "The specified {0} {1} is invalid.";

	private long maxMemoryUsageinBytes = 2147483648L;

	[Property(Name = "keyField", DisplayName = "_Key field", DefaultValue = "\"key\"", Description = "Field to generate the dictionary key from", Example = "keyField=\"firstName\"", Role = "InputField")]
	public string KeyField { get; set; }

	[Property(Name = "assemblyMajorVersion", DisplayName = "Dictionary assembly major version", Description = "The major version number used when creating the Dictionary assemblies", DefaultValue = "\"0\"")]
	[PropertySuggestedValue(Value = "1")]
	public string AssemblyMajorVersion { get; set; }

	[Property(Name = "assemblyMinorVersion", DisplayName = "Dictionary assembly minor version", Description = "The minor version number used when creating the Dictionary assemblies", DefaultValue = "\"0\"")]
	[PropertySuggestedValue(Value = "0")]
	public string AssemblyMinorVersion { get; set; }

	[Property(Name = "assemblyBuildVersion", DisplayName = "Dictionary assembly build version", Description = "The build version number used when creating the Dictionary assemblies. If not specified the version will be generated.")]
	public string AssemblyBuildVersion { get; set; }

	[Property(Name = "assemblyRevisionVersion", DisplayName = "Dictionary assembly revision version", Description = "The revision version number used when creating the Dictionary assemblies. If not specified the version will be generated.")]
	public string AssemblyRevisionVersion { get; set; }

	[Property(Name = "signingKeyFile", Role = "FileName", DisplayName = "Signing key filename")]
	public string SigningKeyFile { get; set; }

	[Property(Name = "delaySign", DisplayName = "DelaySign", Description = "Whether the signing Key is a delay sign key.")]
	public bool DelaySign { get; set; }

	[Property(Name = "filename", DisplayName = "_File name", Description = "Name of the dictionary file to create.", Example = "filename=\"c:\\\\output\\\\spellcheck.dll\"", Role = "FileName")]
	[Validate(/*Could not decode attribute arguments.*/)]
	public string FileName { get; set; }

	[Property(Name = "fastTraversable", DisplayName = "FastTraversable", Description = "Whether the dictionary is fast traversable (more efficient completions/fuzzy matching at cost of larger file/memory size).")]
	public bool FastTraversable { get; set; }

	public long MaxMemoryInBytes
	{
		get
		{
			return maxMemoryUsageinBytes;
		}
		set
		{
			maxMemoryUsageinBytes = value;
		}
	}

	public long MaxMemoryInKilobytes
	{
		get
		{
			return maxMemoryUsageinBytes / 1024;
		}
		set
		{
			maxMemoryUsageinBytes = value * 1024;
		}
	}

	[Property(Name = "maxMemoryInMegabytes", DisplayName = "MaxMemoryInMegabytes")]
	public long MaxMemoryInMegabytes
	{
		get
		{
			return maxMemoryUsageinBytes / 1048576;
		}
		set
		{
			maxMemoryUsageinBytes = value * 1024 * 1024;
		}
	}

	[Property(Name = "dictionarySizeLimit", DisplayName = "DictionarySizeLimit", Description = "Limit the size of the dictionary to the given size.")]
	public long? DictionarySizeLimit { get; set; }

	public Edge PrimaryInput => ((OperatorBase)(object)this).Inputs[0];

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (!OperatorPropertyParseUtils.IsPropertyValue(AssemblyMajorVersion) && !OperatorPropertyParseUtils.TryParseProperty<int>(AssemblyMajorVersion, out var _))
		{
			status.AddError(string.Format(CultureInfo.InvariantCulture, "The specified {0} {1} is invalid.", new object[2] { "AssemblyMajorVersion", AssemblyMajorVersion }));
		}
		if (!OperatorPropertyParseUtils.IsPropertyValue(AssemblyMinorVersion) && !OperatorPropertyParseUtils.TryParseProperty<int>(AssemblyMinorVersion, out var _))
		{
			status.AddError(string.Format(CultureInfo.InvariantCulture, "The specified {0} {1} is invalid.", new object[2] { "AssemblyMinorVersion", AssemblyMinorVersion }));
		}
		if (!OperatorPropertyParseUtils.IsPropertyValue(AssemblyBuildVersion) && !OperatorPropertyParseUtils.TryParseProperty<int?>(AssemblyBuildVersion, out var _))
		{
			status.AddError(string.Format(CultureInfo.InvariantCulture, "The specified {0} {1} is invalid.", new object[2] { "AssemblyBuildVersion", AssemblyBuildVersion }));
		}
		if (!OperatorPropertyParseUtils.IsPropertyValue(AssemblyRevisionVersion) && !OperatorPropertyParseUtils.TryParseProperty<int?>(AssemblyRevisionVersion, out var _))
		{
			status.AddError(string.Format(CultureInfo.InvariantCulture, "The specified {0} {1} is invalid.", new object[2] { "AssemblyRevisionVersion", AssemblyRevisionVersion }));
		}
	}
}
