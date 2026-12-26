/*
 * RigAssembler
 * ------------
 * Purpose: Builds and updates a physical rig instance from a chassis and part loadout.
 * Usage:   Spawns the ChassisView prefab under RigView.ChassisRoot, caches its
 *          RigHardPoint sockets, instantiates matching RigModuleView prefabs onto
 *          those sockets, initializes them with RigContext, and recalculates stats.
 */

using System.Collections.Generic;
using Project.Scripts.Rigs.Chassis;
using Project.Scripts.Rigs.Chassis.View;
using Project.Scripts.Rigs.Core.Model;
using Project.Scripts.Rigs.Modules.View;
using UnityEngine;

namespace Project.Scripts.Rigs.Core
{
    public sealed class RigAssembler
    {
        public void Assemble(
            RigView rigView,
            RigContext context,
            ChassisDefinition chassisDefinition,
            IReadOnlyDictionary<string, RigPartDefinition> socketLoadout)
        {
            if (rigView == null || context == null || chassisDefinition == null)
            {
                Debug.LogError("[RigAssembler] Cannot assemble rig: missing RigView, RigContext, or ChassisDefinition.");
                return;
            }

            ClearExistingRig(rigView, context);

            ChassisView chassisInstance = null;
            if (chassisDefinition.chassisPrefab != null)
            {
                chassisInstance = Object.Instantiate(
                    chassisDefinition.chassisPrefab,
                    rigView.ChassisRoot,
                    false
                );
                chassisInstance.transform.localPosition = Vector3.zero;
                chassisInstance.transform.localRotation = Quaternion.identity;
                chassisInstance.CacheHardPoints();
            }

            rigView.CacheHardPoints();
            context.SetRigStructure(rigView, chassisDefinition, chassisInstance);

            if (socketLoadout == null)
            {
                return;
            }

            foreach (KeyValuePair<string, RigPartDefinition> entry in socketLoadout)
            {
                AttachModuleToSocket(rigView, context, entry.Key, entry.Value);
            }

            context.RecalculateStats();
        }

        public bool AttachModuleToSocket(
            RigView rigView,
            RigContext context,
            string socketId,
            RigPartDefinition partDefinition)
        {
            if (rigView == null || context == null || partDefinition == null || partDefinition.viewPrefab == null)
            {
                return false;
            }

            RigHardPoint hardPoint = rigView.FindHardPoint(socketId);
            if (hardPoint == null)
            {
                hardPoint = rigView.FindFirstAvailableHardPoint(partDefinition.slotType);
            }

            if (hardPoint == null || !hardPoint.CanAccept(partDefinition))
            {
                Debug.LogWarning($"[RigAssembler] No compatible hardpoint found for part '{partDefinition.partId}' (socket '{socketId}').");
                return false;
            }

            DetachModuleFromSocket(context, hardPoint);

            RigModuleView moduleInstance = Object.Instantiate(partDefinition.viewPrefab);
            hardPoint.Attach(moduleInstance);
            moduleInstance.Initialize(context, partDefinition);
            context.RegisterModule(moduleInstance);

            return true;
        }

        public void DetachModuleFromSocket(RigContext context, RigHardPoint hardPoint)
        {
            if (hardPoint == null || !hardPoint.IsOccupied)
            {
                return;
            }

            RigModuleView existing = hardPoint.Detach();
            if (existing != null)
            {
                context?.UnregisterModule(existing);
                existing.Detach();
            }
        }

        public void ClearExistingRig(RigView rigView, RigContext context)
        {
            if (rigView != null && rigView.HardPoints != null)
            {
                for (int i = 0; i < rigView.HardPoints.Count; i++)
                {
                    DetachModuleFromSocket(context, rigView.HardPoints[i]);
                }
            }

            if (context != null)
            {
                if (context.ChassisView != null)
                {
                    Object.Destroy(context.ChassisView.gameObject);
                }

                context.ClearModules();
            }
        }
    }
}