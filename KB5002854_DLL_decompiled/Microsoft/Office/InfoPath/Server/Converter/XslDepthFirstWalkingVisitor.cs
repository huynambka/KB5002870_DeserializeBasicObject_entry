using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal abstract class XslDepthFirstWalkingVisitor
{
	internal const string DebugCategory = "Dbg: Xsl Visitor";

	private const int MaxTreeDepth = 200;

	private int _treeDepth;

	private int TreeDepth
	{
		get
		{
			return _treeDepth;
		}
		set
		{
			_treeDepth = value;
			if (_treeDepth > 200)
			{
				throw new XslRecursiveDepthException();
			}
		}
	}

	internal XslDepthFirstWalkingVisitor()
	{
		TreeDepth = 0;
	}

	internal virtual void VisitStyleSheet(XslStyleSheet styleSheet)
	{
		TreeDepth++;
		try
		{
			foreach (XslImport import in styleSheet.Imports)
			{
				VisitImport(import);
			}
			foreach (XslInclude include in styleSheet.Includes)
			{
				VisitInclude(include);
			}
			foreach (XslStripSpace stripSpace in styleSheet.StripSpaces)
			{
				VisitStripSpace(stripSpace);
			}
			foreach (XslPreserveSpace preserveSpace in styleSheet.PreserveSpaces)
			{
				VisitPreserveSpace(preserveSpace);
			}
			foreach (XslOutput output in styleSheet.Outputs)
			{
				VisitOutput(output);
			}
			foreach (XslKey key in styleSheet.Keys)
			{
				VisitKey(key);
			}
			foreach (XslDecimalFormat decimalFormat in styleSheet.DecimalFormats)
			{
				VisitDecimalFormat(decimalFormat);
			}
			foreach (XslAttributeSet attributeSet in styleSheet.AttributeSets)
			{
				VisitAttributeSet(attributeSet);
			}
			foreach (XslVariable variable in styleSheet.Variables)
			{
				VisitVariable(variable);
			}
			foreach (XslParam parameter in styleSheet.Parameters)
			{
				VisitParam(parameter);
			}
			foreach (XslTemplate template in styleSheet.Templates)
			{
				VisitTemplate(template);
			}
			foreach (XslNamespaceAlias namespaceAlias in styleSheet.NamespaceAliases)
			{
				VisitNamespaceAlias(namespaceAlias);
			}
		}
		finally
		{
			TreeDepth--;
		}
	}

	internal virtual void VisitTemplate(XslTemplate template)
	{
		TreeDepth++;
		try
		{
			foreach (XslInstruction childInstruction in template.ChildInstructions)
			{
				VisitInstruction(childInstruction);
			}
		}
		finally
		{
			TreeDepth--;
		}
	}

	internal virtual void VisitInstruction(XslInstruction instruction)
	{
		TreeDepth++;
		try
		{
			switch (instruction.InstructionType)
			{
			case XslInstructionType.ApplyTemplates:
				VisitApplyTemplates((XslApplyTemplates)instruction);
				break;
			case XslInstructionType.CallTemplate:
				VisitCallTemplate((XslCallTemplate)instruction);
				break;
			case XslInstructionType.ApplyImports:
				VisitApplyImports((XslApplyImports)instruction);
				break;
			case XslInstructionType.ForEach:
				VisitForEach((XslForEach)instruction);
				break;
			case XslInstructionType.ValueOf:
				VisitValueOf((XslValueOf)instruction);
				break;
			case XslInstructionType.CopyOf:
				VisitCopyOf((XslCopyOf)instruction);
				break;
			case XslInstructionType.Number:
				VisitNumber((XslNumber)instruction);
				break;
			case XslInstructionType.Choose:
				VisitChoose((XslChoose)instruction);
				break;
			case XslInstructionType.If:
				VisitIf((XslIf)instruction);
				break;
			case XslInstructionType.Text:
				VisitText((XslText)instruction);
				break;
			case XslInstructionType.Copy:
				VisitCopy((XslCopy)instruction);
				break;
			case XslInstructionType.Variable:
				VisitVariable((XslVariable)instruction);
				break;
			case XslInstructionType.Message:
				VisitMessage((XslMessage)instruction);
				break;
			case XslInstructionType.FallBack:
				VisitFallBack((XslFallBack)instruction);
				break;
			case XslInstructionType.ProcessingInstruction:
				VisitProcessingInstruction((XslProcessingInstruction)instruction);
				break;
			case XslInstructionType.Comment:
				VisitComment((XslComment)instruction);
				break;
			case XslInstructionType.Element:
				VisitElement((XslElement)instruction);
				break;
			case XslInstructionType.Attribute:
				VisitAttribute((XslAttribute)instruction);
				break;
			default:
				throw new InfoPathException("Unsupported InstructionType");
			}
		}
		finally
		{
			TreeDepth--;
		}
	}

	internal virtual void VisitNamespaceAlias(XslNamespaceAlias namespaceAlias)
	{
	}

	internal virtual void VisitValueOf(XslValueOf valueOf)
	{
		TreeDepth++;
		try
		{
			VisitChildInstructions(valueOf);
		}
		finally
		{
			TreeDepth--;
		}
	}

	internal virtual void VisitImport(XslImport import)
	{
	}

	internal virtual void VisitInclude(XslInclude include)
	{
	}

	internal virtual void VisitStripSpace(XslStripSpace stripSpace)
	{
	}

	internal virtual void VisitPreserveSpace(XslPreserveSpace preserveSpace)
	{
	}

	internal virtual void VisitOutput(XslOutput output)
	{
	}

	internal virtual void VisitKey(XslKey key)
	{
	}

	internal virtual void VisitDecimalFormat(XslDecimalFormat decimalFormat)
	{
	}

	internal virtual void VisitCopyOf(XslCopyOf copyOf)
	{
	}

	internal virtual void VisitNumber(XslNumber number)
	{
	}

	internal virtual void VisitApplyTemplates(XslApplyTemplates applyTemplates)
	{
		TreeDepth++;
		try
		{
			foreach (XslSort item in applyTemplates.SortOrder)
			{
				VisitSort(item);
			}
			foreach (XslWithParam parameter in applyTemplates.Parameters)
			{
				VisitWithParam(parameter);
			}
		}
		finally
		{
			TreeDepth--;
		}
	}

	internal virtual void VisitApplyImports(XslApplyImports applyImports)
	{
	}

	internal virtual void VisitForEach(XslForEach forEach)
	{
		TreeDepth++;
		try
		{
			foreach (XslSort item in forEach.SortOrder)
			{
				VisitSort(item);
			}
			VisitChildInstructions(forEach);
		}
		finally
		{
			TreeDepth--;
		}
	}

	internal virtual void VisitSort(XslSort sort)
	{
	}

	internal virtual void VisitIf(XslIf ifElement)
	{
		TreeDepth++;
		try
		{
			VisitChildInstructions(ifElement);
		}
		finally
		{
			TreeDepth--;
		}
	}

	internal virtual void VisitChoose(XslChoose choose)
	{
		TreeDepth++;
		try
		{
			foreach (XslWhen condition in choose.Conditions)
			{
				VisitWhen(condition);
			}
			if (choose.Otherwise != null && !choose.Conditions[0].Test.Contains("ipApp:GetMajorVersion()"))
			{
				VisitOtherwise(choose.Otherwise);
			}
		}
		finally
		{
			TreeDepth--;
		}
	}

	internal virtual void VisitWhen(XslWhen when)
	{
		TreeDepth++;
		try
		{
			VisitChildInstructions(when);
		}
		finally
		{
			TreeDepth--;
		}
	}

	internal virtual void VisitOtherwise(XslOtherwise otherwise)
	{
		TreeDepth++;
		try
		{
			VisitChildInstructions(otherwise);
		}
		finally
		{
			TreeDepth--;
		}
	}

	internal virtual void VisitAttributeSet(XslAttributeSet attributeSet)
	{
	}

	internal virtual void VisitCallTemplate(XslCallTemplate callTemplate)
	{
	}

	internal virtual void VisitWithParam(XslWithParam withParam)
	{
		TreeDepth++;
		try
		{
			VisitChildInstructions(withParam);
		}
		finally
		{
			TreeDepth--;
		}
	}

	internal virtual void VisitVariable(XslVariable variable)
	{
		TreeDepth++;
		try
		{
			VisitChildInstructions(variable);
		}
		finally
		{
			TreeDepth--;
		}
	}

	internal virtual void VisitParam(XslParam param)
	{
		TreeDepth++;
		try
		{
			VisitChildInstructions(param);
		}
		finally
		{
			TreeDepth--;
		}
	}

	internal virtual void VisitText(XslText text)
	{
	}

	internal virtual void VisitProcessingInstruction(XslProcessingInstruction processingInstruction)
	{
		TreeDepth++;
		try
		{
			VisitChildInstructions(processingInstruction);
		}
		finally
		{
			TreeDepth--;
		}
	}

	internal virtual void VisitElement(XslElement element)
	{
		TreeDepth++;
		try
		{
			VisitAttributes(element.Attributes);
			VisitChildInstructions(element);
		}
		finally
		{
			TreeDepth--;
		}
	}

	internal virtual void VisitAttributes(XslAttributes attributes)
	{
		TreeDepth++;
		try
		{
			foreach (XslAttribute attribute in attributes)
			{
				VisitAttribute(attribute);
			}
		}
		finally
		{
			TreeDepth--;
		}
	}

	internal virtual void VisitAttribute(XslAttribute attribute)
	{
		TreeDepth++;
		try
		{
			VisitChildInstructions(attribute);
		}
		finally
		{
			TreeDepth--;
		}
	}

	internal virtual void VisitComment(XslComment comment)
	{
		TreeDepth++;
		try
		{
			VisitChildInstructions(comment);
		}
		finally
		{
			TreeDepth--;
		}
	}

	internal virtual void VisitCopy(XslCopy copy)
	{
		TreeDepth++;
		try
		{
			VisitChildInstructions(copy);
		}
		finally
		{
			TreeDepth--;
		}
	}

	internal virtual void VisitMessage(XslMessage message)
	{
		TreeDepth++;
		try
		{
			VisitChildInstructions(message);
		}
		finally
		{
			TreeDepth--;
		}
	}

	internal virtual void VisitFallBack(XslFallBack fallBack)
	{
		TreeDepth++;
		try
		{
			VisitChildInstructions(fallBack);
		}
		finally
		{
			TreeDepth--;
		}
	}

	internal void VisitChildInstructions(XslInstruction instruction)
	{
		TreeDepth++;
		try
		{
			foreach (XslInstruction childInstruction in instruction.ChildInstructions)
			{
				VisitInstruction(childInstruction);
			}
		}
		finally
		{
			TreeDepth--;
		}
	}
}
