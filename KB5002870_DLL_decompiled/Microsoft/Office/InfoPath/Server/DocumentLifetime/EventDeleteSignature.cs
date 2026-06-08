using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class EventDeleteSignature : Event
{
	private enum Arguments
	{
		Delete,
		SignatureIndex,
		DataDefinitionName,
		ArgumentCount
	}

	private const int InvalidIndex = -1;

	private bool _delete;

	private int _signatureIndex = -1;

	private string _dataDefinitionName;

	internal override int NumberOfArguments => 3;

	internal override EventType Type => EventType.DeleteSignature;

	internal override bool ChangesDocument => true;

	internal EventDeleteSignature()
	{
	}

	protected override bool TryParseArgument(int argumentIndex, string argument)
	{
		if (argumentIndex < 0 || argumentIndex >= NumberOfArguments)
		{
			return false;
		}
		switch ((Arguments)argumentIndex)
		{
		case Arguments.Delete:
			if (!bool.TryParse(argument, out _delete))
			{
				_signatureIndex = -1;
			}
			break;
		case Arguments.SignatureIndex:
			if (!int.TryParse(argument, out _signatureIndex))
			{
				_signatureIndex = -1;
			}
			break;
		case Arguments.DataDefinitionName:
			_dataDefinitionName = argument;
			break;
		}
		return true;
	}

	internal override void Play(Document document, BindingServices bindingServices, EventLogProcessor eventLogProcessor)
	{
		if (_delete)
		{
			bool flag = false;
			if (_dataDefinitionName != null && document.Solution.SignatureDefinitions.ContainsKey(_dataDefinitionName))
			{
				flag = document.Signatures.RemoveSignature(_signatureIndex, _dataDefinitionName);
				document.Solution.SignatureDefinitions.ProcessDocumentSignatures(document, firstLoad: false);
			}
			if (!flag)
			{
				throw new InfoPathLocalizedException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.SignatureToDeleteNotFound));
			}
		}
	}
}
