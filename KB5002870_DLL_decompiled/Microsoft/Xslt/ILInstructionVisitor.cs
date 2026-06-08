using System;
using System.Reflection.Emit;

namespace Microsoft.Xslt;

internal abstract class ILInstructionVisitor
{
	public virtual void VisitInlineBrTargetInstruction(InlineBrTargetInstruction instr)
	{
	}

	public virtual void VisitInlineFieldInstruction(InlineFieldInstruction instr)
	{
	}

	public virtual void VisitInlineIInstruction(InlineIInstruction instr)
	{
	}

	public virtual void VisitInlineI8Instruction(InlineI8Instruction instr)
	{
	}

	public virtual void VisitInlineMethodInstruction(InlineMethodInstruction instr)
	{
	}

	public virtual void VisitInlineNoneInstruction(InlineNoneInstruction instr)
	{
	}

	public virtual void VisitInlineRInstruction(InlineRInstruction instr)
	{
	}

	public virtual void VisitInlineSigInstruction(InlineSigInstruction instr)
	{
	}

	public virtual void VisitInlineStringInstruction(InlineStringInstruction instr)
	{
	}

	public virtual void VisitInlineSwitchInstruction(InlineSwitchInstruction instr)
	{
	}

	public virtual void VisitInlineTokInstruction(InlineTokInstruction instr)
	{
	}

	public virtual void VisitInlineTypeInstruction(InlineTypeInstruction instr)
	{
	}

	public virtual void VisitInlineVarInstruction(InlineVarInstruction instr)
	{
	}

	public virtual void VisitShortInlineBrTargetInstruction(ShortInlineBrTargetInstruction instr)
	{
	}

	public virtual void VisitShortInlineIInstruction(ShortInlineIInstruction instr)
	{
	}

	public virtual void VisitShortInlineRInstruction(ShortInlineRInstruction instr)
	{
	}

	public virtual void VisitShortInlineVarInstruction(ShortInlineVarInstruction instr)
	{
	}

	public virtual void VisitILInstruction(ILInstruction instr)
	{
		if (instr != null)
		{
			switch (instr.OpCode.OperandType)
			{
			case OperandType.InlineBrTarget:
				VisitInlineBrTargetInstruction((InlineBrTargetInstruction)instr);
				break;
			case OperandType.InlineField:
				VisitInlineFieldInstruction((InlineFieldInstruction)instr);
				break;
			case OperandType.InlineI:
				VisitInlineIInstruction((InlineIInstruction)instr);
				break;
			case OperandType.InlineI8:
				VisitInlineI8Instruction((InlineI8Instruction)instr);
				break;
			case OperandType.InlineMethod:
				VisitInlineMethodInstruction((InlineMethodInstruction)instr);
				break;
			case OperandType.InlineNone:
				VisitInlineNoneInstruction((InlineNoneInstruction)instr);
				break;
			case OperandType.InlineR:
				VisitInlineRInstruction((InlineRInstruction)instr);
				break;
			case OperandType.InlineSig:
				VisitInlineSigInstruction((InlineSigInstruction)instr);
				break;
			case OperandType.InlineString:
				VisitInlineStringInstruction((InlineStringInstruction)instr);
				break;
			case OperandType.InlineSwitch:
				VisitInlineSwitchInstruction((InlineSwitchInstruction)instr);
				break;
			case OperandType.InlineTok:
				VisitInlineTokInstruction((InlineTokInstruction)instr);
				break;
			case OperandType.InlineType:
				VisitInlineTypeInstruction((InlineTypeInstruction)instr);
				break;
			case OperandType.InlineVar:
				VisitInlineVarInstruction((InlineVarInstruction)instr);
				break;
			case OperandType.ShortInlineBrTarget:
				VisitShortInlineBrTargetInstruction((ShortInlineBrTargetInstruction)instr);
				break;
			case OperandType.ShortInlineI:
				VisitShortInlineIInstruction((ShortInlineIInstruction)instr);
				break;
			case OperandType.ShortInlineR:
				VisitShortInlineRInstruction((ShortInlineRInstruction)instr);
				break;
			case OperandType.ShortInlineVar:
				VisitShortInlineVarInstruction((ShortInlineVarInstruction)instr);
				break;
			default:
				throw new BadImageFormatException("Unexpected OperandType.");
			}
		}
	}
}
