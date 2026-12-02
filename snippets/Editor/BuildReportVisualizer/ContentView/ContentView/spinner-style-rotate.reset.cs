// op: replace
//
// ▼ anchor（ローディングを隠すときにスピナーの回転を戻す行。VisualElement.transform は Unity 6000.2 以降で廃止予定）
// 上流: spinner.transform.rotation = Quaternion.identity;
spinner\.transform\.rotation\s*=\s*Quaternion\.identity\s*;
//
// ▼ body
{{marker}}
spinner.style.rotate = new Rotate(new Angle(0f, AngleUnit.Degree));
