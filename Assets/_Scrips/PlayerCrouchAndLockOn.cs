// ============================================================================
// FILE: PlayerCrouchAndLockOn.cs
// Chứa: Crouch System, Lock-On System
// ============================================================================

using System.Collections.Generic;
using UnityEngine;

namespace PlayerControllerSystem
{
    // ========== CROUCH SYSTEM ==========
    public class PlayerCrouchSystem
    {
        private readonly CharacterController _controller;
        private readonly CapsuleConfiguration _config;
        private readonly PlayerGroundCheck _groundCheck;

        private bool _isCrouching;
        private bool _crouchKeyPressed;
        private bool _isSliding;
        private bool _cannotStandUp;

        public bool IsCrouching => _isCrouching;
        public bool CrouchKeyPressed => _crouchKeyPressed;
        public bool IsSliding => _isSliding;

        public PlayerCrouchSystem(CharacterController controller, CapsuleConfiguration config,
                                 PlayerGroundCheck groundCheck)
        {
            _controller = controller;
            _config = config;
            _groundCheck = groundCheck;
        }

        public void ActivateCrouch()
        {
            _crouchKeyPressed = true;

            if (_groundCheck.IsGrounded)
            {
                SetCapsuleSize(true);
                _isCrouching = true;
            }
        }

        public void DeactivateCrouch()
        {
            _crouchKeyPressed = false;

            if (!_cannotStandUp && !_isSliding)
            {
                SetCapsuleSize(false);
                _isCrouching = false;
            }
        }

        public void ForceCrouchOff()
        {
            SetCapsuleSize(false);
            _isCrouching = false;
        }

        public void ActivateSliding()
        {
            _isSliding = true;
        }

        public void DeactivateSliding()
        {
            _isSliding = false;
        }

        private void SetCapsuleSize(bool crouching)
        {
            if (crouching)
            {
                _controller.center = new Vector3(0f, _config.CrouchingCentre, 0f);
                _controller.height = _config.CrouchingHeight;
            }
            else
            {
                _controller.center = new Vector3(0f, _config.StandingCentre, 0f);
                _controller.height = _config.StandingHeight;
            }
        }

        public void CheckCeilingHeight(Transform transform, Transform frontRayPos, LayerMask groundLayerMask)
        {
            float rayDistance = Mathf.Infinity;
            float minimumStandingHeight = _config.StandingHeight - frontRayPos.localPosition.y;

            Vector3 midpoint = new Vector3(transform.position.x,
                                           transform.position.y + frontRayPos.localPosition.y,
                                           transform.position.z);

            if (Physics.Raycast(midpoint, transform.TransformDirection(Vector3.up),
                              out RaycastHit ceilingHit, rayDistance, groundLayerMask))
            {
                _cannotStandUp = ceilingHit.distance < minimumStandingHeight;
            }
            else
            {
                _cannotStandUp = false;
            }
        }

        public bool CanStandUp()
        {
            return !_cannotStandUp;
        }
    }

    // ========== LOCK-ON SYSTEM ==========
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
}