using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyRunState : EnemyBaseState
{
    private float _initialXPosition;
    private float _currentXPosition;
    private float _targetXPosition;
    private EnemyRun runEnemy;

    public EnemyRunState(EnemyBase enemy, EnemyStateMachine2 enemyStateMachine2) : base(enemy,
        enemyStateMachine2)
    {
        runEnemy = enemy as EnemyRun;
    }

    public override void EnterState()
    {
        base.EnterState();
        _initialXPosition = enemy.transform.position.x;
        _targetXPosition = _initialXPosition + 15;
    }

    public override void FrameUpdate()
    {
        base.FrameUpdate();
        _currentXPosition = enemy.transform.position.x;
        EnemyRunningAway(runEnemy.runawaySpeed);

        if (_currentXPosition >= _targetXPosition)
        {
            runEnemy.runawaySpeed = 0f;
        }
    }

    public override void ExitState()
    {
        base.ExitState();
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }

    public override void AnimationTrigger(EnemyBase.AnimationTriggerType triggerType)
    {
        base.AnimationTrigger(triggerType);
    }

    public void EnemyRunningAway(float enemyRunningAwaySpeed)
    {
        enemy.transform.Translate(Vector2.left * enemyRunningAwaySpeed * Time.deltaTime);
    }
}