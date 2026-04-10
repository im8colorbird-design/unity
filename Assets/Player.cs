using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Player : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float rotationSpeed = 10f;
    public float attackRange = 2f;

    public Animator animator;

    private Rigidbody rb;
    private Transform target;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true; // �Ѿ��� ����
    }

    void Update()
    {
        HandleMouseInput();
    }

    void FixedUpdate()
    {
        Move();
        //HandleAttack();
    }

    void Move()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 move = new Vector3(h, 0, v).normalized;

        if (target != null)
        {
            // Ÿ�� ���� ���� �ڵ� ����
            Vector3 dir = (target.position - transform.position).normalized;
            dir.y = 0;
            move = dir;
        }

        // �̵�
        rb.linearVelocity = new Vector3(move.x * moveSpeed, rb.linearVelocity.y, move.z * moveSpeed);

        // ȸ��
        if (move.magnitude > 0.1f)
        {
            Quaternion lookRotation = Quaternion.LookRotation(move);
            rb.MoveRotation(Quaternion.Lerp(rb.rotation, lookRotation, rotationSpeed * Time.fixedDeltaTime));
        }
    }

    void HandleMouseInput()
    {
        if (Input.GetMouseButtonDown(1)) // ��Ŭ��
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                if (hit.collider.CompareTag("Enemy"))
                {
                    target = hit.transform;
                }
                else
                {
                    target = null;
                }
            }
        }
    }

    void HandleAttack()
    {
        if (target == null) return;

        float distance = Vector3.Distance(transform.position, target.position);

        if (distance <= attackRange)
        {
            rb.linearVelocity = Vector3.zero;

            Debug.Log("����!");
            // TODO: �ִϸ��̼� / ������ ó��
        }
    }
}