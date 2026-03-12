import axios from "axios";

// const total=500;
// const url=[];

// for (let i=0;i<total;i++){
//     url.push(`https://dummyjson.com/users/${i}`);
// }

// console.log(url);
const total = 50;
const UrlsToCall = [];

for (let i = 0; i < total; i++) {
  UrlsToCall.push(`https://dummyjson.com/users/${i + 1}`);
}

function Chaining(UrlsToCall, IndexToStop) {
  let chain;
  let baseDelay = 1000;
  let totalDelay = 0;

  for (let i = 0; i < IndexToStop; i++) {

    // count++;
    chain = Promise.resolve(chain)
      .then(() => axios.get(UrlsToCall[i]))
      .then(res => {
        totalDelay = totalDelay + baseDelay * (i + 1);
        setTimeout(() => {
          console.log(res.data.id);
          //console.log(`executed after ${baseDelay * (i + i)}ms`);
        }, totalDelay);

        // console.log(res.data.id);
        // console.log(baseDelay);
      })

      // .then(data=>(`Res is: ${i+1}`, data))
      .catch(err => console.error(`Error in ${i + 1}:`, err))

  }

  return chain;
}


// console.log(url);

Chaining(UrlsToCall, 8)
//.then(console.log("done"));

