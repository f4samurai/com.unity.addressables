// op: replace
//
// ▼ anchor（50ms ごとにスピナーを 10 度回す2行）
// 上流: var currentRotation = spinner.transform.rotation.eulerAngles.z;
//       spinner.transform.rotation = Quaternion.Euler(0, 0, currentRotation + 10);
var\s+currentRotation\s*=\s*spinner\.transform\.rotation\.eulerAngles\.z\s*;\s*spinner\.transform\.rotation\s*=\s*Quaternion\.Euler\(\s*0\s*,\s*0\s*,\s*currentRotation\s*\+\s*10\s*\)\s*;
//
// ▼ body（前回書いたインラインの style の値から回す。resolvedStyle はレイアウトの後でしか更新されない）
{{marker}}
var currentRotation = spinner.style.rotate.value.angle.ToDegrees();
spinner.style.rotate = new Rotate(new Angle(currentRotation + 10, AngleUnit.Degree));
