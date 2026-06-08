using System.Globalization;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal class GeneratedFiles : IBinarySerializable
{
	private SolutionFile _cssFile;

	private SolutionFile _viewScriptFile;

	private string _fileNamePrefix;

	internal SolutionFile CssFile
	{
		get
		{
			return _cssFile;
		}
		set
		{
			_cssFile = value;
			_cssFile.Name = _fileNamePrefix + _cssFile.Name;
			ULS.SendTraceTag(1831953272u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Solution file name (for view css) adjusted to {0}", _cssFile.Name);
		}
	}

	internal SolutionFile ViewScriptFile
	{
		get
		{
			return _viewScriptFile;
		}
		set
		{
			_viewScriptFile = value;
			_viewScriptFile.Name = _fileNamePrefix + _viewScriptFile.Name;
			ULS.SendTraceTag(1831953273u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Solution file name (for view script) adjusted to {0}", _viewScriptFile.Name);
		}
	}

	internal GeneratedFiles(EnhancedBinaryReader reader, Solution solution)
	{
		Deserialize(reader, solution);
	}

	internal GeneratedFiles(string viewPrefix, Browser browser)
	{
		_fileNamePrefix = string.Format(CultureInfo.InvariantCulture, "viewNr-{0}-{1}-", new object[2] { viewPrefix, browser.Name });
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write(_cssFile);
		writer.Write(_viewScriptFile);
	}

	internal void Deserialize(EnhancedBinaryReader reader, Solution solution)
	{
		_cssFile = new SolutionFile(solution, reader);
		_viewScriptFile = new SolutionFile(solution, reader);
	}
}
