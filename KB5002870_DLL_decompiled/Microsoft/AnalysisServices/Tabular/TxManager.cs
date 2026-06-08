using System.Collections.Generic;
using System.Linq;

namespace Microsoft.AnalysisServices.Tabular;

internal class TxManager
{
	private TxSavepoint currentSavepoint;

	internal TxSavepoint CurrentSavepoint => currentSavepoint;

	internal TxManager()
	{
	}

	internal void CreateInitialSavepoint(string name)
	{
		AddSavepoint(name);
	}

	internal void RevertToSavepoint(TxSavepoint targetSavepoint)
	{
		bool flag = false;
		for (TxSavepoint prev = CurrentSavepoint; prev != null; prev = prev.Prev)
		{
			if (prev == targetSavepoint)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			throw Utils.CreateOopsException("Attempt to revert to a savepoint which doesn't belong to savepoint chain");
		}
		List<TxSavepoint> list = new List<TxSavepoint>();
		for (TxSavepoint txSavepoint = targetSavepoint; txSavepoint != null; txSavepoint = txSavepoint.Prev)
		{
			list.Add(txSavepoint);
		}
		for (TxSavepoint prev2 = CurrentSavepoint; prev2 != targetSavepoint; prev2 = prev2.Prev)
		{
			foreach (ITxObjectBody item in prev2.AllBodies.ToList())
			{
				ITxObjectBody txObjectBody = null;
				txObjectBody = item;
				while (txObjectBody != null && txObjectBody.Savepoint != null && !list.Contains(txObjectBody.Savepoint))
				{
					txObjectBody = txObjectBody.CreatedFrom;
				}
				if (txObjectBody != null && item != txObjectBody)
				{
					for (ITxObjectBody txObjectBody2 = item; txObjectBody2 != txObjectBody; txObjectBody2 = txObjectBody2.CreatedFrom)
					{
						txObjectBody2.Savepoint.UnregisterBody(txObjectBody2);
					}
					item.Owner.Body = txObjectBody;
					item.Owner.NotifyBodyReverted();
				}
			}
		}
		currentSavepoint = targetSavepoint;
	}

	internal void AddSavepoint(string name)
	{
		TxSavepoint txSavepoint = new TxSavepoint();
		txSavepoint.Name = name;
		txSavepoint.Prev = currentSavepoint;
		txSavepoint.TxManager = this;
		currentSavepoint = txSavepoint;
	}

	internal void CreateInitialSavepointsForModel(Model model, bool createBeginTx, bool modelIsSynced)
	{
		if (model.TxManager == null)
		{
			model.TxManager = this;
		}
		if (createBeginTx)
		{
			AddSavepoint("BeginTransaction");
		}
		AddSavepoint("Synced");
		if (!modelIsSynced)
		{
			Utils.Verify(model.body.CreatedFrom == null);
			model.body.CreatedFrom = new Model.Body(model)
			{
				Id = 1uL
			};
			currentSavepoint.RegisterBody(model.body.CreatedFrom);
			AddSavepoint("Modified");
		}
		model.AddModelTreeIntoCurrentSavepoint();
	}
}
