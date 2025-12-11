using UnityEngine;
using System.Collections.Generic;

public class SimpleCarController : MonoBehaviour
{
    public List<AxleInfo> axleInfos;
    public float maxMotorTorque = 1500f;
    public float maxSteeringAngle = 30f;

    public float steeringSpeed = 90f; // 1秒あたりどれだけハンドルを回すか
    private float currentSteerAngle = 0f;

    // ハンドルUI
    public RectTransform steeringWheelUI;  // Unity UI のハンドル画像

    public float maxBrakeTorque = 2000f;

    private void FixedUpdate()
    {
        float motor = maxMotorTorque * Input.GetAxis("Vertical");


        float brake = 0f;
        if (Input.GetKey(KeyCode.Space))  // ← 好きなキーに変更可
            brake = maxBrakeTorque;


        //------------------------------------------
        // ① ステア角を保持する処理
        //------------------------------------------
        float horizontal = Input.GetAxis("Horizontal");

        // 左右キーで角度増減（減衰せず保持される）
        currentSteerAngle += horizontal * steeringSpeed * Time.fixedDeltaTime;

        // clamp（上限）
        currentSteerAngle = Mathf.Clamp(currentSteerAngle, -maxSteeringAngle, maxSteeringAngle);

        //------------------------------------------
        // ② WheelCollider にステア角を適用
        //------------------------------------------
        foreach (AxleInfo axleInfo in axleInfos)
        {
            if (axleInfo.steering)
            {
                axleInfo.leftWheel.steerAngle = currentSteerAngle;
                axleInfo.rightWheel.steerAngle = currentSteerAngle;
            }
            if (axleInfo.motor)
            {
                axleInfo.leftWheel.motorTorque = motor;
                axleInfo.rightWheel.motorTorque = motor;
            }

            // ★ ブレーキ適用（全輪 or 前後だけでもOK）
            axleInfo.leftWheel.brakeTorque = brake;
            axleInfo.rightWheel.brakeTorque = brake;

            // ③ 見た目のホイールメッシュを更新
            ApplyLocalPositionToVisuals(axleInfo.leftWheel);
            ApplyLocalPositionToVisuals(axleInfo.rightWheel);
        }

        //------------------------------------------
        // ④ UIハンドル回転
        //------------------------------------------
        if (steeringWheelUI != null)
        {
            steeringWheelUI.localRotation = Quaternion.Euler(0, 0, -currentSteerAngle * 10f);
            // ※ 10倍くらい回さないと見た目の回転が小さすぎる
        }
    }

    // 見た目のホイール(メッシュ)を WheelCollider に合わせて更新
    private void ApplyLocalPositionToVisuals(WheelCollider collider)
    {
        if (collider.transform.childCount == 0)
            return;

        Transform visualWheel = collider.transform.GetChild(0);

        Vector3 pos;
        Quaternion rot;
        collider.GetWorldPose(out pos, out rot);

        visualWheel.position = pos;
        visualWheel.rotation = rot;
    }
}




[System.Serializable]
public class AxleInfo
{
    public WheelCollider leftWheel;
    public WheelCollider rightWheel;
    public bool motor;
    public bool steering;
}
