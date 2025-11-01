using System.Collections.Generic;
using UnityEngine;

public class PlayerLockOnSystem
{
    private readonly Transform _playerTransform;
    private readonly CameraController _cameraController;
    private readonly List<GameObject> _targetCandidates = new List<GameObject>();

    private Transform _targetLockOnPos;
    private GameObject _currentLockOnTarget;
    private bool _isLockedOn;

    public bool IsLockedOn => _isLockedOn;
    public GameObject CurrentTarget => _currentLockOnTarget;

    public PlayerLockOnSystem(Transform playerTransform, CameraController cameraController)
    {
        _playerTransform = playerTransform;
        _cameraController = cameraController;
        _targetLockOnPos = playerTransform.Find("TargetLockOnPos");
    }

    public void AddTargetCandidate(GameObject newTarget)
    {
        if (newTarget != null && !_targetCandidates.Contains(newTarget))
        {
            _targetCandidates.Add(newTarget);
        }
    }

    public void RemoveTarget(GameObject targetToRemove)
    {
        if (_targetCandidates.Contains(targetToRemove))
        {
            _targetCandidates.Remove(targetToRemove);
        }
    }

    public void ToggleLockOn()
    {
        EnableLockOn(!_isLockedOn);
    }

    public void EnableLockOn(bool enable)
    {
        _isLockedOn = enable;
        _cameraController.LockOn(enable, _targetLockOnPos);

        if (enable && _currentLockOnTarget != null)
        {
            _currentLockOnTarget.GetComponent<ObjectLockOn>()?.Highlight(true, true);
        }
    }

    public void UpdateBestTarget()
    {
        GameObject newBestTarget = CalculateBestTarget();

        if (!_isLockedOn)
        {
            _currentLockOnTarget = newBestTarget;

            if (_currentLockOnTarget != null)
            {
                _currentLockOnTarget.GetComponent<ObjectLockOn>()?.Highlight(true, false);
            }
        }
        else
        {
            if (_targetCandidates.Contains(_currentLockOnTarget))
            {
                _currentLockOnTarget.GetComponent<ObjectLockOn>()?.Highlight(true, true);
            }
            else
            {
                _currentLockOnTarget = newBestTarget;
                EnableLockOn(false);
            }
        }
    }

    private GameObject CalculateBestTarget()
    {
        if (_targetCandidates.Count == 0)
        {
            return null;
        }

        if (_targetCandidates.Count == 1)
        {
            return _targetCandidates[0];
        }

        GameObject bestTarget = null;
        float bestTargetScore = 0f;

        foreach (GameObject target in _targetCandidates)
        {
            target.GetComponent<ObjectLockOn>()?.Highlight(false, false);

            float distance = Vector3.Distance(_playerTransform.position, target.transform.position);
            float distanceScore = 1 / distance * 100;

            Vector3 targetDirection = target.transform.position - _cameraController.GetCameraPosition();
            float angleInView = Vector3.Dot(targetDirection.normalized, _cameraController.GetCameraForward());
            float angleScore = angleInView * 40;

            float totalScore = distanceScore + angleScore;

            if (totalScore > bestTargetScore)
            {
                bestTargetScore = totalScore;
                bestTarget = target;
            }
        }

        return bestTarget;
    }

    public void UpdateLockOnPosition()
    {
        if (_isLockedOn && _currentLockOnTarget != null)
        {
            _targetLockOnPos.position = _currentLockOnTarget.transform.position;
        }
    }
}