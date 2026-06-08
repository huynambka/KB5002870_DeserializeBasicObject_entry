using System;
using System.IO;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.SharePoint.UserCode;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

[Serializable]
internal sealed class RemoteConversionContext : SPUserCodeExecutionContext
{
	private ConversionContext _context;

	private byte[] _solutionData;

	private SolutionIdentity _solutionId;

	private byte[] _urlManagerData;

	private byte[] _formsServiceData;

	internal ConversionContext LocalContext => _context;

	internal byte[] SolutionData => _solutionData;

	internal SolutionIdentity SolutionInfo => _solutionId;

	internal byte[] UrlManagerData => _urlManagerData;

	internal byte[] FormsServiceData => _formsServiceData;

	internal RemoteConversionContext(ConversionContext context, byte[] solutionData, SolutionIdentity solutionId, Guid wspSolutionGuid)
	{
		((SPUserCodeExecutionContext)this).SolutionId = wspSolutionGuid;
		((SPUserCodeExecutionContext)this).SolutionValidatorsHash = null;
		_context = context;
		_solutionData = solutionData;
		_solutionId = solutionId;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			using (EnhancedBinaryWriter writer = new EnhancedBinaryWriter(memoryStream))
			{
				UrlManager.SerializeToBinaryWriter(writer);
			}
			_urlManagerData = memoryStream.ToArray();
		}
		using MemoryStream memoryStream2 = new MemoryStream();
		using (EnhancedBinaryWriter writer2 = new EnhancedBinaryWriter(memoryStream2))
		{
			FormsServiceWrapper.Serialize(writer2);
		}
		_formsServiceData = memoryStream2.ToArray();
	}
}
