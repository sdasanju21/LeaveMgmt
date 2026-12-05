export function makeAjaxCall(method, url, data = null, isJson = true) {
  const token = document.querySelector('meta[name="csrf-token"]').getAttribute("content");
  return new Promise((resolve, reject) => {
    const xhr = new XMLHttpRequest();
    xhr.open(method, url, true);
    xhr.onload = function () {
      if (xhr.status >= 200 && xhr.status <= 300) {
        try {
          resolve(xhr.responseText);
        } catch (err) {
          resolve(xhr.responseText);
        }
      } else {
        reject(
          new Error(
            `AJAX request failed with status ${xhr.status} ${xhr.statusText} `,
          ),
        );
      }
    };

    xhr.onerror = function () {
      reject(new Error("Network error or request failed.."));
    };
    if (isJson) {
      xhr.setRequestHeader("Content-Type", "application/json; charset=UTF-8");
      xhr.setRequestHeader("X-CSRF-TOKEN", token);
    }
    xhr.send(data);
  });
}

export async function fetchData(url, method, data = null) {
  try {
    let response = await fetch(url, {
      method: method,
      headers: {
        "Content-Type": "application/json",
        charset: "UTF-8",
      },
      body: JSON.stringify(data),
    });
    if (response.ok) {
      let result = await response.json();
      return result;
    } else {
      throw new Error(`HTTP error! Status: ${response.status}`);
    }
  } catch (error) {
    new Error(error);
  }
}
