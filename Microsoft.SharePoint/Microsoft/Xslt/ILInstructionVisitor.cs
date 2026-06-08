using System;
using System.Reflection.Emit;

namespace Microsoft.Xslt
{
	// Token: 0x02002E2C RID: 11820
	internal abstract class ILInstructionVisitor
	{
		// Token: 0x0601C94B RID: 117067 RVA: 0x009C1689 File Offset: 0x009BF889
		public virtual void VisitInlineBrTargetInstruction(InlineBrTargetInstruction instr)
		{
		}

		// Token: 0x0601C94C RID: 117068 RVA: 0x009C168B File Offset: 0x009BF88B
		public virtual void VisitInlineFieldInstruction(InlineFieldInstruction instr)
		{
		}

		// Token: 0x0601C94D RID: 117069 RVA: 0x009C168D File Offset: 0x009BF88D
		public virtual void VisitInlineIInstruction(InlineIInstruction instr)
		{
		}

		// Token: 0x0601C94E RID: 117070 RVA: 0x009C168F File Offset: 0x009BF88F
		public virtual void VisitInlineI8Instruction(InlineI8Instruction instr)
		{
		}

		// Token: 0x0601C94F RID: 117071 RVA: 0x009C1691 File Offset: 0x009BF891
		public virtual void VisitInlineMethodInstruction(InlineMethodInstruction instr)
		{
		}

		// Token: 0x0601C950 RID: 117072 RVA: 0x009C1693 File Offset: 0x009BF893
		public virtual void VisitInlineNoneInstruction(InlineNoneInstruction instr)
		{
		}

		// Token: 0x0601C951 RID: 117073 RVA: 0x009C1695 File Offset: 0x009BF895
		public virtual void VisitInlineRInstruction(InlineRInstruction instr)
		{
		}

		// Token: 0x0601C952 RID: 117074 RVA: 0x009C1697 File Offset: 0x009BF897
		public virtual void VisitInlineSigInstruction(InlineSigInstruction instr)
		{
		}

		// Token: 0x0601C953 RID: 117075 RVA: 0x009C1699 File Offset: 0x009BF899
		public virtual void VisitInlineStringInstruction(InlineStringInstruction instr)
		{
		}

		// Token: 0x0601C954 RID: 117076 RVA: 0x009C169B File Offset: 0x009BF89B
		public virtual void VisitInlineSwitchInstruction(InlineSwitchInstruction instr)
		{
		}

		// Token: 0x0601C955 RID: 117077 RVA: 0x009C169D File Offset: 0x009BF89D
		public virtual void VisitInlineTokInstruction(InlineTokInstruction instr)
		{
		}

		// Token: 0x0601C956 RID: 117078 RVA: 0x009C169F File Offset: 0x009BF89F
		public virtual void VisitInlineTypeInstruction(InlineTypeInstruction instr)
		{
		}

		// Token: 0x0601C957 RID: 117079 RVA: 0x009C16A1 File Offset: 0x009BF8A1
		public virtual void VisitInlineVarInstruction(InlineVarInstruction instr)
		{
		}

		// Token: 0x0601C958 RID: 117080 RVA: 0x009C16A3 File Offset: 0x009BF8A3
		public virtual void VisitShortInlineBrTargetInstruction(ShortInlineBrTargetInstruction instr)
		{
		}

		// Token: 0x0601C959 RID: 117081 RVA: 0x009C16A5 File Offset: 0x009BF8A5
		public virtual void VisitShortInlineIInstruction(ShortInlineIInstruction instr)
		{
		}

		// Token: 0x0601C95A RID: 117082 RVA: 0x009C16A7 File Offset: 0x009BF8A7
		public virtual void VisitShortInlineRInstruction(ShortInlineRInstruction instr)
		{
		}

		// Token: 0x0601C95B RID: 117083 RVA: 0x009C16A9 File Offset: 0x009BF8A9
		public virtual void VisitShortInlineVarInstruction(ShortInlineVarInstruction instr)
		{
		}

		// Token: 0x0601C95C RID: 117084 RVA: 0x009C16AC File Offset: 0x009BF8AC
		public virtual void VisitILInstruction(ILInstruction instr)
		{
			if (instr == null)
			{
				return;
			}
			switch (instr.OpCode.OperandType)
			{
			case OperandType.InlineBrTarget:
				this.VisitInlineBrTargetInstruction((InlineBrTargetInstruction)instr);
				return;
			case OperandType.InlineField:
				this.VisitInlineFieldInstruction((InlineFieldInstruction)instr);
				return;
			case OperandType.InlineI:
				this.VisitInlineIInstruction((InlineIInstruction)instr);
				return;
			case OperandType.InlineI8:
				this.VisitInlineI8Instruction((InlineI8Instruction)instr);
				return;
			case OperandType.InlineMethod:
				this.VisitInlineMethodInstruction((InlineMethodInstruction)instr);
				return;
			case OperandType.InlineNone:
				this.VisitInlineNoneInstruction((InlineNoneInstruction)instr);
				return;
			case OperandType.InlineR:
				this.VisitInlineRInstruction((InlineRInstruction)instr);
				return;
			case OperandType.InlineSig:
				this.VisitInlineSigInstruction((InlineSigInstruction)instr);
				return;
			case OperandType.InlineString:
				this.VisitInlineStringInstruction((InlineStringInstruction)instr);
				return;
			case OperandType.InlineSwitch:
				this.VisitInlineSwitchInstruction((InlineSwitchInstruction)instr);
				return;
			case OperandType.InlineTok:
				this.VisitInlineTokInstruction((InlineTokInstruction)instr);
				return;
			case OperandType.InlineType:
				this.VisitInlineTypeInstruction((InlineTypeInstruction)instr);
				return;
			case OperandType.InlineVar:
				this.VisitInlineVarInstruction((InlineVarInstruction)instr);
				return;
			case OperandType.ShortInlineBrTarget:
				this.VisitShortInlineBrTargetInstruction((ShortInlineBrTargetInstruction)instr);
				return;
			case OperandType.ShortInlineI:
				this.VisitShortInlineIInstruction((ShortInlineIInstruction)instr);
				return;
			case OperandType.ShortInlineR:
				this.VisitShortInlineRInstruction((ShortInlineRInstruction)instr);
				return;
			case OperandType.ShortInlineVar:
				this.VisitShortInlineVarInstruction((ShortInlineVarInstruction)instr);
				return;
			}
			throw new BadImageFormatException("Unexpected OperandType.");
		}
	}
}
