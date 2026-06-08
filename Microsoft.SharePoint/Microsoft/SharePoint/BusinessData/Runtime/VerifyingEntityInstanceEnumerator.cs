using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x02003732 RID: 14130
	internal class VerifyingEntityInstanceEnumerator : MarshalByRefObject, IEntityInstanceEnumerator, IEnumerator<IEntityInstance>, IDisposable, IEnumerator, ICloseable
	{
		// Token: 0x06020AC2 RID: 133826 RVA: 0x00B58C8A File Offset: 0x00B56E8A
		internal VerifyingEntityInstanceEnumerator(IEntityInstanceEnumerator internalEnumerator, ICollection<Identity> inputChecker)
		{
			this.innerEnumerator = internalEnumerator;
			this.inputs = new List<Identity>(inputChecker);
			this.outputs = new Dictionary<Identity, bool>();
		}

		// Token: 0x1700A667 RID: 42599
		// (get) Token: 0x06020AC3 RID: 133827 RVA: 0x00B58CB0 File Offset: 0x00B56EB0
		public ISharedEntityState SharedEntityState
		{
			get
			{
				return this.innerEnumerator.SharedEntityState;
			}
		}

		// Token: 0x1700A668 RID: 42600
		// (get) Token: 0x06020AC4 RID: 133828 RVA: 0x00B58CBD File Offset: 0x00B56EBD
		public IEntityInstance Current
		{
			get
			{
				return this.innerEnumerator.Current;
			}
		}

		// Token: 0x06020AC5 RID: 133829 RVA: 0x00B58CCA File Offset: 0x00B56ECA
		public void Dispose()
		{
			this.innerEnumerator.Dispose();
		}

		// Token: 0x1700A669 RID: 42601
		// (get) Token: 0x06020AC6 RID: 133830 RVA: 0x00B58CD7 File Offset: 0x00B56ED7
		object IEnumerator.Current
		{
			get
			{
				return this.innerEnumerator.Current;
			}
		}

		// Token: 0x06020AC7 RID: 133831 RVA: 0x00B58CE4 File Offset: 0x00B56EE4
		public bool MoveNext()
		{
			bool flag;
			do
			{
				flag = this.innerEnumerator.MoveNext();
			}
			while (flag && this.innerEnumerator.Current.AdapterObject == null);
			if (flag)
			{
				Identity identity = this.innerEnumerator.Current.GetIdentity();
				if (this.outputs.ContainsKey(identity))
				{
					throw new InvalidOperationException("Back-End returned duplicate items");
				}
				this.outputs.Add(identity, true);
				if (this.outputs.Count > this.inputs.Count)
				{
					throw new InvalidOperationException("Back-end returned more than the input");
				}
			}
			else if (this.outputs.Count < this.inputs.Count)
			{
				throw new PartialBulkReadException("The returned identities are not enough", null, this.inputs, this.outputs.Keys);
			}
			return flag;
		}

		// Token: 0x06020AC8 RID: 133832 RVA: 0x00B58DA5 File Offset: 0x00B56FA5
		public void Reset()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06020AC9 RID: 133833 RVA: 0x00B58DAC File Offset: 0x00B56FAC
		public void Close()
		{
			this.innerEnumerator.Close();
		}

		// Token: 0x0401AA26 RID: 109094
		private IEntityInstanceEnumerator innerEnumerator;

		// Token: 0x0401AA27 RID: 109095
		private ICollection<Identity> inputs;

		// Token: 0x0401AA28 RID: 109096
		private IDictionary<Identity, bool> outputs;
	}
}
