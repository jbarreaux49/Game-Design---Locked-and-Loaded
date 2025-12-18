using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public abstract class CharacterController : MonoBehaviour
{
    [Header("Character Settings")]
    [SerializeField] protected float moveSpeed = 5f;
    public float OffsetY { get; private set; } = 0.3f;
    [SerializeField] public float overlapCheckSize = 1f;
    protected bool isMoving;
    protected CharacterAnimator _animator;

    protected virtual void Start()
    {
        _animator = GetComponent<CharacterAnimator>();
        SetPositionAndSnapToTile(transform.position);
    }

    public void SetPositionAndSnapToTile(Vector2 pos)
    {
        transform.position = pos;
    }

    protected IEnumerator Move(Vector2 moveVector, Action OnMoveOver = null)
    {
        _animator.MoveX = Mathf.Clamp(moveVector.x, -1f, 1f);
        _animator.MoveY = Mathf.Clamp(moveVector.y, -1f, 1f);

        var targetPos = transform.position + (Vector3)moveVector;
        
        if (!IsWalkable(targetPos))
            yield break;

        isMoving = true;

        while ((targetPos - transform.position).sqrMagnitude > Mathf.Epsilon)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
            yield return null;
        }

        transform.position = targetPos;
        isMoving = false;
        OnMoveOver?.Invoke();
    }

    public virtual void HandleUpdate()
    {
        _animator.IsMoving = isMoving;
    }

   protected bool IsWalkable(Vector3 targetPos)
{
    return !Physics2D.OverlapCircle(targetPos, overlapCheckSize, LayerMask.GetMask("SolidObjects", "Interactable", "SolidObjects3"));
}

}